using UnityEngine;

namespace SimulationCourse
{
    public sealed class GateCourse : MonoBehaviour
    {
        private static readonly Color PendingColor = new Color(0.65f, 0.65f, 0.65f);
        private static readonly Color NextColor = new Color(1f, 0.8f, 0.1f);
        private static readonly Color PassedColor = new Color(0.2f, 0.8f, 0.3f);

        [SerializeField] private Rigidbody _vehicle;
        [SerializeField] private Gate[] _gates;

        private bool _running;

        public int Passed { get; private set; }
        public int Total => _gates == null ? 0 : _gates.Length;
        public bool Finished => Passed >= Total;
        public float Elapsed { get; private set; }

        private void Awake()
        {
            if (_vehicle == null || _gates == null || _gates.Length == 0)
            {
                Debug.LogError("Назначьте Vehicle и массив Gates в GateCourse.", this);
                enabled = false;
                return;
            }

            for (int i = 0; i < _gates.Length; i++)
            {
                if (_gates[i] == null)
                {
                    Debug.LogError($"В массиве Gates не назначена рамка с индексом {i}.", this);
                    enabled = false;
                    return;
                }

                _gates[i].Bind(this, i);
            }

            RefreshColors();
        }

        private void Update()
        {
            if (_running && !Finished) Elapsed += Time.deltaTime;
        }

        public void OnGateEntered(Gate gate, Rigidbody body)
        {
            if (body != _vehicle || Finished || gate.Index != Passed) return;
            if (Vector3.Dot(body.linearVelocity, gate.transform.forward) <= 0f) return;

            _running = true;
            Passed++;
            RefreshColors();
        }

        private void RefreshColors()
        {
            for (int i = 0; i < _gates.Length; i++)
            {
                _gates[i].SetColor(
                    i < Passed ? PassedColor :
                    i == Passed ? NextColor : PendingColor
                );
            }
        }
    }
}