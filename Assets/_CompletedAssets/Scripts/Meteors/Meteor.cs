using UnityEngine;
using System.Collections;
using FMODUnity;
using FMOD.Studio;

namespace CompleteProject
{
    [RequireComponent(typeof(Rigidbody))]
    public class Meteor : MonoBehaviour
    {
        [HideInInspector]
        public float initialHeight = 30f;

        [Header("Meteor Properties")]
        public int damage = 50;
        public GameObject shadowPrefab;

        [Header("FMOD Events")]
        [FMODUnity.EventRef]
        public string meteorFlyingSound;
        [FMODUnity.EventRef]
        public string meteorHitSound;

        public EventInstance meteorHitEvent;

        public string heightParameterName = "Meteor_Height";
        
        private GameObject shadowInstance;
        private bool hasLanded = false;
        private float groundY = 0f;

        private Rigidbody rb;


        private void Start()
        {
            rb = GetComponent<Rigidbody>();

            // FMOD Instance Creation
            meteorHitEvent = RuntimeManager.CreateInstance(meteorFlyingSound);
            RuntimeManager.AttachInstanceToGameObject(meteorHitEvent, transform, rb);
            meteorHitEvent.start();

            if (shadowPrefab)
            {
                Vector3 shadowPos = new Vector3(transform.position.x, groundY + 0.05f, transform.position.z);
                shadowInstance = Instantiate(shadowPrefab, shadowPos, Quaternion.Euler(90f, 0f, 0f));
            }
            else
            {
                Debug.LogWarning("No shadowPrefab");
            }

            rb.useGravity = true;
        }

        private void Update()
        {
            float height = transform.position.y - groundY;

            meteorHitEvent.setParameterByName(heightParameterName, height);

            if (shadowInstance)
            {
                //Debug.DrawRay(shadowInstance.transform.position, Vector3.up * 2f, Color.green);

                // The lower the bigger + less transparent
                float maxScale = 2f;
                float minScale = 0.2f;
                float t = Mathf.InverseLerp(initialHeight, groundY, transform.position.y);
                float scale = Mathf.Lerp(minScale, maxScale, t);

                shadowInstance.transform.localScale = new Vector3(scale, scale, 1f);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (hasLanded) return;

            RuntimeManager.PlayOneShotAttached(meteorHitSound, gameObject);
            meteorHitEvent.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            meteorHitEvent.release();

            hasLanded = true;

            DealDamageInRadius(3f);
            Destroy(shadowInstance);
            StartCoroutine(DestroyAfterDelay(10f));
        }

        private void DealDamageInRadius(float radius)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, radius);
            foreach (var hit in hits)
            {
                var playerHealth = hit.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                    continue;
                }

                var enemyHealth = hit.GetComponent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(damage, transform.position);
                }
            }
        }

        private IEnumerator DestroyAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            Destroy(gameObject);
        }
    }
}