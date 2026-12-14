using UnityEngine;

namespace SimulationCourse
{
    public sealed class DroneHUD : MonoBehaviour
    {
        [SerializeField] private GateCourse course;
        [SerializeField] private DroneAutoLevel stabilizer;

        private void OnGUI()
        {
            GUI.color = Color.white;
            GUI.Box(new Rect(12, 12, 700, 300), "");

            GUIStyle bigStyle = new GUIStyle(GUI.skin.label);
            bigStyle.fontSize = 32;

            string score = course != null
                ? $"Рамки: {course.Passed}/{course.Total}"
                : "Рамки: не подключены";

            string timer = course != null
                ? $"Время: {course.Elapsed:0.0} c"
                : "";

            string stabilization = stabilizer != null && stabilizer.StabilizationEnabled
                ? "Стабилизатор: ВКЛ (Tab)"
                : "Стабилизатор: ВЫКЛ (Tab)";

            GUI.Label(new Rect(24, 24, 450, 50), score, bigStyle);
            GUI.Label(new Rect(24, 80, 450, 50), timer, bigStyle);
            GUI.Label(new Rect(24, 130, 700, 50), stabilization, bigStyle);
        }
    }
}