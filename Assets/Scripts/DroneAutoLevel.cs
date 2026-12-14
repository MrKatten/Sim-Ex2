using UnityEngine;

namespace SimulationCourse
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class DroneAutoLevel : MonoBehaviour
    {
        [Header("Стабилизатор")]
        [SerializeField] private bool stabilizationEnabled = true;
        [SerializeField, Min(0f)] private float strength = 8f;
        [SerializeField, Min(0f)] private float angularDamping = 3f;

        private Rigidbody _body;

        public bool StabilizationEnabled
        {
            get => stabilizationEnabled;
            set => stabilizationEnabled = value;
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            if (!stabilizationEnabled) return;

            // Ошибка между текущим направлением "вверх" дрона и мировым вверх.
            Quaternion error = Quaternion.FromToRotation(transform.up, Vector3.up);
            error.ToAngleAxis(out float angle, out Vector3 axis);

            if (angle > 180f) angle -= 360f;
            if (float.IsNaN(axis.x) || axis.sqrMagnitude < 0.0001f) axis = Vector3.zero;

            Vector3 correction = axis.normalized * (angle * Mathf.Deg2Rad * strength);
            Vector3 damping = -_body.angularVelocity * angularDamping;

            _body.AddTorque(correction + damping, ForceMode.Acceleration);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Tab))
                stabilizationEnabled = !stabilizationEnabled;
        }
    }
}