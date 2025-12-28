using UnityEngine;
using UnitySampleAssets.CrossPlatformInput;
using FMODUnity;
using System.Collections;
using FMOD.Studio;

namespace CompleteProject
{
    public class PlayerMovement : MonoBehaviour
    {
        public float speed = 6f;            
        public float speedUpValue = 8f;
        public float speedUpDuration = 10f;

        private Coroutine speedUpRoutine;
        private Vector3 movement;           
        private Animator anim;              
        private Rigidbody playerRigidbody;  

        [Header("FMOD Event")]
        [EventRef]
        public string soundSpeedUpCollect;

        void Awake ()
        {
            anim = GetComponent <Animator> ();
            playerRigidbody = GetComponent <Rigidbody> ();
        }

        void PlaySound(string path)
        {
            FMODUnity.RuntimeManager.PlayOneShot(path);
        }

        void FixedUpdate ()
        {
            float h = CrossPlatformInputManager.GetAxisRaw("Horizontal");
            float v = CrossPlatformInputManager.GetAxisRaw("Vertical");

            // RUCH: Teraz przekazujemy sterowanie do poprawionej funkcji Move
            Move (h, v);

            // ANIMACJA
            Animating (h, v);
            
            // UWAGA: Metoda Turning() została usunięta/wyczyszczona poniżej, 
            // ponieważ obrotem zajmuje się teraz skrypt "MyCamera" na kamerze.
        }

        void Move (float h, float v)
        {
            // KLUCZOWA ZMIANA:
            // Obliczamy kierunek względem przodu i boków transformacji gracza
            // Dzięki temu 'W' zawsze idzie tam, gdzie patrzy przód obiektu (Body)
            movement = (transform.right * h) + (transform.forward * v);
            
            // Normalizujemy, żeby chodzenie "na ukos" nie było szybsze
            movement = movement.normalized * speed * Time.fixedDeltaTime;

            // Poruszamy RigidBody do nowej pozycji
            playerRigidbody.MovePosition (transform.position + movement);
        }

        // Metoda Turning jest pusta, bo obrót lewo-prawo robi skrypt kamery 
        // poprzez Body.Rotate(Vector3.up * MouseX)
        void Turning () 
        { 
            // Stara logika celowania myszką po podłodze została usunięta,
            // aby nie "blokować" obrotu kamery.
        }

        void Animating (float h, float v)
        {
            bool walking = h != 0f || v != 0f;
            anim.SetBool ("IsWalking", walking);
        }

        public void SpeedUp()
        {
            if (speedUpRoutine != null)
                StopCoroutine(speedUpRoutine);

            speedUpRoutine = StartCoroutine(SpeedUpEffect(speedUpDuration));
            RuntimeManager.PlayOneShotAttached(soundSpeedUpCollect, gameObject);

            float newAnimSpeed = speedUpValue / speed;
            anim.speed = newAnimSpeed;
            anim.SetFloat("WalkingSpeed", newAnimSpeed);
            
            // Resetujemy prędkość po czasie
            Invoke("ResetSpeed", speedUpDuration);
        }

        public void ResetSpeed()
        {
            anim.speed = 1f;
            anim.SetFloat("WalkingSpeed", 1f);
        }

        private IEnumerator SpeedUpEffect(float effectDuration)
        {
            float updateInterval = 0.1f;
            float timer = 0f;

            while (timer < effectDuration)
            {
                float normalizedValue = Mathf.Clamp01(1f - (timer / effectDuration));
                RuntimeManager.StudioSystem.setParameterByName("Player_Speed", normalizedValue);
                yield return new WaitForSeconds(updateInterval);
                timer += updateInterval;
            }

            RuntimeManager.StudioSystem.setParameterByName("Player_Speed", 0f);
            speedUpRoutine = null;
        }
    }
}