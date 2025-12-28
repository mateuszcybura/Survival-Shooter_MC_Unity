using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyCamera : MonoBehaviour
{
    public float MouseX;
    public float MouseY;
    public float Sensitivity = 200f; // Zwiększyłem, żeby nie "muliło"

    public Transform Body;
    public Transform Head;

    private float Angle = 0f;

    void Start()
    {
        // Blokuje kursor na środku ekranu i go ukrywa
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // Pobieranie danych z myszki
        MouseX = Input.GetAxis("Mouse X") * Sensitivity * Time.deltaTime;
        MouseY = Input.GetAxis("Mouse Y") * Sensitivity * Time.deltaTime;

        // OBRÓT NA BOKI: Obracamy całe ciało (Body)
        if (Body != null)
        {
            Body.Rotate(Vector3.up * MouseX);
        }

        // OBRÓT GÓRA-DÓŁ: Obracamy tylko "Głowę" (Head)
        Angle -= MouseY;
        Angle = Mathf.Clamp(Angle, -45f, 45f); // Zwiększyłem zakres dla wygody
        
        if (Head != null)
        {
            Head.localRotation = Quaternion.Euler(Angle, 0, 0);
        }
    }
}