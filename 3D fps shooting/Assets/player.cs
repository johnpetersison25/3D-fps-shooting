using System;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    [SerializeField] float mouseSensitivity = 500f;

    public Vector3 velocity;

    public CharacterController micontroller;
    public Transform miCamera; 
    private float verticalCameraRotate;

    public GameObject Bullet;
    public Transform firePosition;

    void Start()
    {

    }

    void Update()
    {
        PlayerMovement();
        PlayerRotation();
        FireBullet();
    }

    private void FireBullet()
    {
        if (Input.GetMouseButtonDown(0))
        {   
            Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, 100f))
            {
                Debug.Log("hit: " + hit.transform.name);
            }

            Instantiate(Bullet, firePosition.transform.position, firePosition.transform.rotation);
        }
    }

    void PlayerMovement()
    {
        float xAxis = Input.GetAxis("Horizontal");
        float zAxis = Input.GetAxis("Vertical");

        Vector3 move = xAxis * transform.right + zAxis * transform.forward;

        micontroller.Move(move * speed * Time.deltaTime);

        velocity.y += Physics.gravity.y * Mathf.Pow(Time.deltaTime, 2);
        micontroller.Move(velocity);

        if (micontroller.isGrounded)
        {
            velocity.y = Physics.gravity.y * Time.deltaTime;
        }
    }

    void PlayerRotation()
    {
            float xMouse = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float yMouse = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

            verticalCameraRotate -= yMouse;
            verticalCameraRotate = Mathf.Clamp(verticalCameraRotate, -90f, 90f);

            transform.Rotate(Vector3.up * xMouse);

            miCamera.localRotation = Quaternion.Euler(verticalCameraRotate, 0f, 0f);
    }

}
