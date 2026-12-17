
using UnityEngine;

namespace ACBA
{
    public class ACBADistractionItem : MonoBehaviour
    {
        [Header("Throw Settings")]
        public float throwForce = 8f;
        public float upwardForce = 2f;

        [Header("Noise Settings")]
        public float noiseRadius = 20f;
        public float noiseDuration = 3f;

        private Rigidbody body;
        private bool hasBeenThrown;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        public void Throw(Vector3 direction)
        {
            if (hasBeenThrown || body == null)
                return;

            hasBeenThrown = true;
            body.isKinematic = false;

            Vector3 force =
                direction.normalized * throwForce +
                Vector3.up * upwardForce;

            body.AddForce(force, ForceMode.Impulse);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!hasBeenThrown)
                return;

            EmitDistractionNoise();
            hasBeenThrown = false;
        }

        private void EmitDistractionNoise()
        {
            ACBANoiseSystem noiseSystem =
                FindObjectOfType<ACBANoiseSystem>();

            if (noiseSystem == null)
                return;

            noiseSystem.EmitNoise(
                transform.position,
                noiseRadius);
        }
    }
}
