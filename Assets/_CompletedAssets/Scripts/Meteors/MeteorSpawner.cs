using UnityEngine;
using System.Collections;

namespace CompleteProject
{
    public class MeteorSpawner : MonoBehaviour
    {
        [Header("Meteor Spawning")]
        public GameObject meteorPrefab;
        public BoxCollider spawnAreaCollider;

        public float spawnHeight = 30f;

        [Header("Cataclysm phase settings")]
        [Tooltip("Starting values of spawn interval range")]
        public float spawnIntervalMin = 20f;
        public float spawnIntervalMax = 30f;

        [Tooltip("Time before cataclysm with alarm lights on [s]")]
        public float preAlarmTime = 5f;
        [Tooltip("Also in [s]")]
        public float cataclysmDuration = 7f;
        [Tooltip("Amount of points to gather until the next cataclysm phase occurs")]
        public int scoreInterval = 50;
        [Tooltip("Parameter that adjusts the multiplier")]
        public float meteorPhaseParameter = 0.1f;

        public Animator alarmLightAnimator;
        public Light sceneLight;

        [Tooltip("This transition refers to scene light fade in and fade out (at least for now)")]
        public float transitionDuration = 3f;

        [Header("FMOD")]
        [Tooltip("Name of your FMOD global parameter. Values 0 - 1")]
        public string FParamMeteors = "Meteors_Falling";

        private int meteorPhase = 0;
        private int meteorPhaseOld = 0;
        private int currentScore;
        private Coroutine activeSpawnLoop;
        private float sceneLightIntensityMax;

        void Awake()
        {
            sceneLightIntensityMax = sceneLight.intensity;
        }

        void Update()
        {
            currentScore = ScoreManager.score;
            Debug.Log("Current score: " + currentScore);

            meteorPhase = currentScore / scoreInterval;
            Debug.Log("Multiplier: " + meteorPhase);

            if (meteorPhase > meteorPhaseOld)
            {
                float finalMultiplier = meteorPhase * meteorPhaseParameter + 1;

                AdjustSpawnSettings(finalMultiplier);

                if (activeSpawnLoop == null)
                {
                    StartAlarm();
                    StartCoroutine(AlarmFadeIn(preAlarmTime));
                }
                else
                {
                    StopCoroutine(activeSpawnLoop);
                    activeSpawnLoop = StartCoroutine(SpawnLoop(cataclysmDuration));
                }

                meteorPhaseOld = meteorPhase;
            }
        }

        public void StartAlarm()
        {
            Debug.Log("Setting off alarm");

            StartCoroutine(SetSceneLightIntensity(0f));                                                     // Decrease global light intensity
            alarmLightAnimator.SetTrigger("StartAlarm");                                                    // Set of alarm light animation
        }

        public void StopAlarm()
        {
            alarmLightAnimator.SetTrigger("StopAlarm");
            StartCoroutine(SetSceneLightIntensity(sceneLightIntensityMax));                                 // Increase global light intensity
        }

        private IEnumerator SetSceneLightIntensity(float targetValue)
        {
            float start = sceneLight.intensity;
            float elapsed = 0f;

            while (elapsed < transitionDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / transitionDuration;
                sceneLight.intensity = Mathf.Lerp(start, targetValue, t);
                yield return null;
            }

            sceneLight.intensity = targetValue;
        }

        private IEnumerator AlarmFadeIn(float fadeTime)
        {
            float elapsedTime = 0f;

            while (elapsedTime <= fadeTime)
            {
                elapsedTime += Time.deltaTime;
                float paramValue = elapsedTime / fadeTime;
                FMODUnity.RuntimeManager.StudioSystem.setParameterByName(FParamMeteors, paramValue);
                yield return null;
            }

            activeSpawnLoop = StartCoroutine(SpawnLoop(cataclysmDuration));
        }

        private IEnumerator SpawnLoop(float duration)
        {
            //yield return new WaitForSeconds(preAlarmTime);

            Debug.Log($"Starting cataclysm for {duration} seconds");

            float elapsedTime = 0f;

            while (elapsedTime <= duration)
            {
                float delay = Random.Range(spawnIntervalMin, spawnIntervalMax);
                yield return new WaitForSeconds(delay);
                SpawnMeteor();
                elapsedTime += delay;
            }

            FMODUnity.RuntimeManager.StudioSystem.setParameterByName(FParamMeteors, 0f);

            StopAlarm();
            activeSpawnLoop = null;
        }

        private void AdjustSpawnSettings(float multiplier)
        {
            if (multiplier == 0) return;

            spawnIntervalMin /= multiplier;
            spawnIntervalMax /= multiplier;

            cataclysmDuration *= multiplier;

            Debug.Log($"Adjusted meteor spawn settings with {multiplier} multiplier. Interval min: {spawnIntervalMin}, interval max: {spawnIntervalMax}, cataclysm duration: {cataclysmDuration}.");
        }

        private void SpawnMeteor()
        {
            if (spawnAreaCollider == null)
            {
                Debug.LogWarning("Spawn area collider is not assigned!");
                return;
            }

            Bounds bounds = spawnAreaCollider.bounds;
            float x = Random.Range(bounds.min.x, bounds.max.x);
            float z = Random.Range(bounds.min.z, bounds.max.z);
            float y = Random.Range(20f, bounds.max.y);
            //float y = spawnAreaCollider.bounds.max.y;

            Debug.Log(bounds);

            Vector3 spawnPosition = new Vector3(x, y, z);

            //Instantiate(meteorPrefab, spawnPosition, Quaternion.identity);

            GameObject meteorGO = Instantiate(meteorPrefab, spawnPosition, Quaternion.identity);
            Meteor meteor = meteorGO.GetComponent<Meteor>();
            if (meteor != null)
            {
                meteor.initialHeight = spawnPosition.y;
            }

            Debug.Log($"Instantiated a meteor at {x} + {z} + {y}");
        }
    }
}