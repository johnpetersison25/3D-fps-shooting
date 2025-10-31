using UnityEngine;

public class CamMove : MonoBehaviour
{
    public Transform miPlayerHead;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;   
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = miPlayerHead.position;
        transform.rotation = miPlayerHead.rotation;
    }
}
