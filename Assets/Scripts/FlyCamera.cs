using UnityEngine;

public class FlyCamera : MonoBehaviour {
    public float moveSpeed = 10f;
    public float lookSpeed = 2f;

    float rotX = 0f;
    float rotY = 0f;

    void Update() {
        // Mouse look
        rotX += Input.GetAxis("Mouse X") * lookSpeed;
        rotY -= Input.GetAxis("Mouse Y") * lookSpeed;
        rotY = Mathf.Clamp(rotY, -90f, 90f);
        transform.rotation = Quaternion.Euler(rotY, rotX, 0);

        // Movement
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical"); 
        float y = 0;

        if (Input.GetKey(KeyCode.E)) y = 1;
        if (Input.GetKey(KeyCode.Q)) y = -1; 

        transform.position += transform.forward * z * moveSpeed * Time.deltaTime;
        transform.position += transform.right * x * moveSpeed * Time.deltaTime;
        transform.position += transform.up * y * moveSpeed * Time.deltaTime;
    }
}