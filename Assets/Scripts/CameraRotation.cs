using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraRotation : MonoBehaviour
{
    public Transform centerOfBoard; // El centro del tablero
    public float rotationSpeed = 10f; // La velocidad de rotación
    public float distance = 10f; // La distancia de la cámara al centro del tablero

    private float currentAngle = 0f; // El ángulo actual en radianes

    void Update()
    {
        // Calcular la nueva posición de la cámara
        float x = centerOfBoard.position.x + distance * Mathf.Cos(currentAngle);
        float z = centerOfBoard.position.z + distance * Mathf.Sin(currentAngle);
        transform.position = new Vector3(x, transform.position.y, z);

        // Asegurarse de que la cámara siempre esté mirando al centro del tablero
        transform.LookAt(centerOfBoard.position);

        // Actualizar el ángulo para el próximo frame
        currentAngle += rotationSpeed * Time.deltaTime;
    }
}
