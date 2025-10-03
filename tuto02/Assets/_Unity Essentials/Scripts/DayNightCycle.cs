using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Tooltip("Duración de un día completo en segundos reales.")]
    public float dayDurationInSeconds = 60f; // Puedes ajustar esto en el Inspector.

    void Update()
    {
        // Calcula cuántos grados debe rotar la luz este frame.
        float rotationSpeed = 360f / dayDurationInSeconds;
        transform.Rotate(Vector3.right, rotationSpeed * Time.deltaTime);
    }
}

