using UnityEngine;

namespace SimulationCourse
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class DroneManualAttitude : MonoBehaviour
    {
        [Header("Управление")]
        [SerializeField, Min(0f)] private float pitchAcceleration = 7f;
        [SerializeField, Min(0f)] private float rollAcceleration = 7f;
        [SerializeField, Min(0f)] private float yawAcceleration = 4f;

        private Rigidbody _body;
        private float _pitch;
        private float _roll;
        private float _yaw;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            _pitch = (Input.GetKey(KeyCode.W) ? 1f : 0f)
                   - (Input.GetKey(KeyCode.S) ? 1f : 0f);

            _roll = (Input.GetKey(KeyCode.D) ? 1f : 0f)
                  - (Input.GetKey(KeyCode.A) ? 1f : 0f);

            _yaw = (Input.GetKey(KeyCode.E) ? 1f : 0f)
                 - (Input.GetKey(KeyCode.Q) ? 1f : 0f);
        }

        private void FixedUpdate()
        {
            // X — тангаж, Y — рыскание, Z — крен.
            Vector3 torque = new Vector3(
                _pitch * pitchAcceleration,
                _yaw * yawAcceleration,
                -_roll * rollAcceleration
            );

            _body.AddRelativeTorque(torque, ForceMode.Acceleration);
        }
    }
}