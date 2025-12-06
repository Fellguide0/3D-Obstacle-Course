using UnityEngine;

public class Door : MonoBehaviour
{
    public Transform doorHinge; // Pivot de la puerta
    public float openAngle = 90f; // ángulo cuando la puerta está abierta
    public float openSpeed = 2f; // velocidad de apertura/cierre
    private bool isOpen = false;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
        // Guardamos la rotación inicial
        closedRotation = doorHinge.localRotation;
        openRotation = Quaternion.Euler(doorHinge.localEulerAngles + new Vector3(0, openAngle, 0));
    }

    void Update()
    {
        // Lerp para suavizar apertura/cierre
        if (isOpen)
            doorHinge.localRotation = Quaternion.Slerp(doorHinge.localRotation, openRotation, Time.deltaTime * openSpeed);
        else
            doorHinge.localRotation = Quaternion.Slerp(doorHinge.localRotation, closedRotation, Time.deltaTime * openSpeed);
    }

    // Función que puedes llamar para abrir/cerrar
    public void ToggleDoor()
    {
        isOpen = !isOpen;
    }
}
