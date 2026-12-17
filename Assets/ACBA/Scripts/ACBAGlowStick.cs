
using UnityEngine;

namespace ACBA
{
    public enum ACBAGlowStickColor
    {
        Green,
        Blue,
        Red
    }

    public class ACBAGlowStick : MonoBehaviour
    {
        [Header("Glow Stick")]
        public ACBAGlowStickColor glowColor =
            ACBAGlowStickColor.Green;

        public Light glowLight;
        public float brightness = 2f;
        public float lifetime = 90f;
        public float throwForce = 7f;
        public bool canAttractEnemy = true;

        private Rigidbody body;
        private float remainingLifetime;
        private bool activated;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            remainingLifetime = lifetime;

            if (glowLight != null)
                glowLight.intensity = 0f;
        }

        private void Update()
        {
            if (!activated)
                return;

            remainingLifetime -= Time.deltaTime;

            if (remainingLifetime <= 0f)
                Deactivate();
        }

        public void Activate()
        {
            if (activated)
                return;

            activated = true;
            remainingLifetime = lifetime;

            if (glowLight != null)
            {
                glowLight.intensity = brightness;
                glowLight.color = GetGlowColor();
            }
        }

        public void Throw(Vector3 direction)
        {
            Activate();

            if (body == null)
                body = GetComponent<Rigidbody>();

            if (body == null)
                return;

            body.isKinematic = false;
            body.AddForce(
                direction.normalized * throwForce,
                ForceMode.Impulse);
        }

        public void Deactivate()
        {
            activated = false;

            if (glowLight != null)
                glowLight.intensity = 0f;

            Destroy(gameObject);
        }

        private Color GetGlowColor()
        {
            switch (glowColor)
            {
                case ACBAGlowStickColor.Blue:
                    return Color.blue;

                case ACBAGlowStickColor.Red:
                    return Color.red;

                default:
                    return Color.green;
            }
        }
    }
}
