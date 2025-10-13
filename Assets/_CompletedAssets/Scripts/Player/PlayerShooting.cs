using UnityEngine;
using UnityEngine.UI;
using UnitySampleAssets.CrossPlatformInput;
using FMODUnity;
using FMOD.Studio;

namespace CompleteProject
{
    public class PlayerShooting : MonoBehaviour
    {
        public int damagePerShot = 20;                  // The damage inflicted by each bullet.
        public float timeBetweenBullets = 0.15f;        // The time between each shot.
        public float range = 100f;                      // The distance the gun can fire.

        public ParticleSystem gunParticles;                    // Reference to the particle system.


        // Weapon Heat variables
        public Slider weaponHeatSlider;
        public ParticleSystem overheatParticles;

        public float maxHeat = 100f;
        public float heatPerShot = 5f;
        public float cooldownRate = 10f; // heat units per second
        public float cooldownDelay = 1.5f; // seconds before cooldown starts

        private float currentHeat = 0f;
        private float cooldownTimer = 0f;
        private bool isOverheated = false;

        //Rigidbody rb;


        float timer;                                    // A timer to determine when to fire.
        Ray shootRay = new Ray();                       // A ray from the gun end forwards.
        RaycastHit shootHit;                            // A raycast hit to get information about what was hit.
        int shootableMask;                              // A layer mask so the raycast only hits things on the shootable layer.
        LineRenderer gunLine;                           // Reference to the line renderer.
        //AudioSource gunAudio;                           // Reference to the audio source.
        Light gunLight;                                 // Reference to the light component.
		public Light faceLight;								// Duh
        float effectsDisplayTime = 0.2f;                // The proportion of the timeBetweenBullets that the effects will display for.

        [Header ("FMOD Events")]
        [FMODUnity.EventRef]
        public string playerShotSound;
        [FMODUnity.EventRef]
        public string playerWeaponCooldownSound;
        public StudioEventEmitter cooldownEmitter;

        [FMODUnity.EventRef]
        public string hitMonsterSound;
        [FMODUnity.EventRef]
        public string hitObstacleSound;

        //EventInstance eventPlayerWeaponCooldown;


        void Awake ()
        {
            // Create a layer mask for the Shootable layer.
            shootableMask = LayerMask.GetMask ("Shootable");
            
            // Set up the references.
            //gunParticles = GetComponent<ParticleSystem> ();
            gunLine = GetComponent <LineRenderer> ();
            //gunAudio = GetComponent<AudioSource> ();
            gunLight = GetComponent<Light> ();
            //faceLight = GetComponentInChildren<Light> ();

            cooldownEmitter.Event = playerWeaponCooldownSound;
            //rb = GetComponentInParent<Rigidbody>();

            //eventPlayerWeaponCooldown = RuntimeManager.CreateInstance(soundPlayerWeaponCooldown);
            //RuntimeManager.AttachInstanceToGameObject(eventPlayerWeaponCooldown, rb.transform, rb);
            //eventPlayerWeaponCooldown.start();
        }


        void Update ()
        {
            // Update FMOD parameter every frame based on currentHeat
            float normalizedHeat = Mathf.Clamp01(currentHeat / maxHeat);
            RuntimeManager.StudioSystem.setParameterByName("Weapon_Heat", normalizedHeat);

            // Update UI slider
            weaponHeatSlider.value = normalizedHeat;

            // Weapon heat update
            if (!isOverheated)
            {
                cooldownTimer += Time.deltaTime;
                if (cooldownTimer >= cooldownDelay && currentHeat > 0f)
                {
                    currentHeat -= cooldownRate * Time.deltaTime;
                    currentHeat = Mathf.Max(currentHeat, 0f);
                }
            }
            else
            {
                currentHeat -= cooldownRate * Time.deltaTime;
                if (currentHeat <= 0f)
                {
                    currentHeat = 0f;
                    isOverheated = false;
                    //eventPlayerWeaponCooldown.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
                    cooldownEmitter.Stop();

                    if (overheatParticles != null && overheatParticles.isPlaying)
                        overheatParticles.Stop();
                }
            }

            // Add the time since Update was last called to the timer.
            timer += Time.deltaTime;

#if !MOBILE_INPUT
            // If the Fire1 button is being press and it's time to fire...
			if(Input.GetButton ("Fire1") && timer >= timeBetweenBullets && Time.timeScale != 0)
            {
                // ... shoot the gun.
                Shoot ();
            }
#else
            // If there is input on the shoot direction stick and it's time to fire...
            if ((CrossPlatformInputManager.GetAxisRaw("Mouse X") != 0 || CrossPlatformInputManager.GetAxisRaw("Mouse Y") != 0) && timer >= timeBetweenBullets)
            {
                // ... shoot the gun
                Shoot();
            }
#endif
            // If the timer has exceeded the proportion of timeBetweenBullets that the effects should be displayed for...
            if(timer >= timeBetweenBullets * effectsDisplayTime)
            {
                // ... disable the effects.
                DisableEffects ();
            }
        }


        public void DisableEffects ()
        {
            // Disable the line renderer and the light.
            gunLine.enabled = false;
			faceLight.enabled = false;
            gunLight.enabled = false;
        }


        void Shoot ()
        {
            if (isOverheated) return;

            // Reset the timer.
            timer = 0f;

            // Play the gun shot audioclip.
            //gunAudio.Play ();

            // Plays the sound
            RuntimeManager.PlayOneShotAttached(playerShotSound, gameObject);


            // Enable the lights.
            gunLight.enabled = true;
			faceLight.enabled = true;

            // Stop the particles from playing if they were, then start the particles.
            gunParticles.Stop ();
            gunParticles.Play ();

            // Enable the line renderer and set it's first position to be the end of the gun.
            gunLine.enabled = true;
            gunLine.SetPosition (0, transform.position);

            // Set the shootRay so that it starts at the end of the gun and points forward from the barrel.
            shootRay.origin = transform.position;
            shootRay.direction = transform.forward;

            // Perform the raycast against gameobjects on the shootable layer and if it hits something...
            if(Physics.Raycast (shootRay, out shootHit, range, shootableMask))
            {
                // Try and find an EnemyHealth script on the gameobject hit.
                EnemyHealth enemyHealth = shootHit.collider.GetComponent <EnemyHealth> ();

                // If the EnemyHealth component exist...
                if(enemyHealth != null)
                {
                    // ... the enemy should take damage.
                    enemyHealth.TakeDamage (damagePerShot, shootHit.point);

                    RuntimeManager.PlayOneShot(hitMonsterSound, shootHit.point);
                }

                // Set the second position of the line renderer to the point the raycast hit.
                gunLine.SetPosition (1, shootHit.point);

                //Debug.Log("Object hit: " + shootHit.collider.tag);
                RuntimeManager.PlayOneShot(hitObstacleSound, shootHit.point);
            }
            // If the raycast didn't hit anything on the shootable layer...
            else
            {
                // ... set the second position of the line renderer to the fullest extent of the gun's range.
                gunLine.SetPosition (1, shootRay.origin + shootRay.direction * range);
            }

            // Weapon heating
            currentHeat += heatPerShot;
            if (currentHeat >= maxHeat)
            {
                isOverheated = true;
                currentHeat = maxHeat;

                if (overheatParticles != null && !overheatParticles.isPlaying)
                    overheatParticles.Play();

                cooldownEmitter.Play();
                //eventPlayerWeaponCooldown.set3DAttributes(RuntimeUtils.To3DAttributes(rb.gameObject));
                //eventPlayerWeaponCooldown.start();
                // handle overheat (disable firing, trigger animation etc.)
            }

            cooldownTimer = 0f; // reset cooldown delay

            // Update FMOD parameter after shot
            float normalizedHeat = Mathf.Clamp01(currentHeat / maxHeat);
            RuntimeManager.StudioSystem.setParameterByName("Weapon_Heat", normalizedHeat);
            // Update UI slider
            weaponHeatSlider.value = normalizedHeat;
        }

        //// Weapon Heat methods
        //private void OnDestroy()
        //{
        //    eventPlayerWeaponCooldown.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        //    eventPlayerWeaponCooldown.release();
        //}
    }
}