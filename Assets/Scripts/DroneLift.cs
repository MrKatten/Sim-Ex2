using UnityEngine;

namespace SimulationCourse
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class DroneLift : MonoBehaviour
    {
        [Header("Тяга")]
        [SerializeField, Min(0f)] private float extraAcceleration = 12f;
        [SerializeField, Min(0f)] private float throttleChangeSpeed = 1.5f;

        private Rigidbody _body;
        private float _throttle;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            float input = 0f;
            if (Input.GetKey(KeyCode.Space)) input += 1f;
            if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
                input -= 1f;

            _throttle = Mathf.Clamp(_throttle + input * throttleChangeSpeed * Time.deltaTime, -1f, 1f);
        }

        private void FixedUpdate()
        {
            // При нулевом газе тяга компенсирует гравитацию и позволяет висеть.
            // Дополнительный газ меняет ускорение вдоль локальной оси Y дрона.
            float acceleration = Physics.gravity.magnitude + _throttle * extraAcceleration;
            acceleration = Mathf.Max(0f, acceleration);

            _body.AddForce(transform.up * (_body.mass * acceleration), ForceMode.Force);
        }
    }
}