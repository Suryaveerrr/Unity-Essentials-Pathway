using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Tooltip("Length of one full day in seconds")]
    [SerializeField] private float dayLengthInSeconds = 120f;

    private void Update()
    {
        if (dayLengthInSeconds <= 0f) return;

        // 360 degrees per full day
        float degreesPerSecond = 360f / dayLengthInSeconds;

        // Rotate around X-axis (to simulate sun rising/setting)
        transform.Rotate(Vector3.right * degreesPerSecond * Time.deltaTime);
    }
}