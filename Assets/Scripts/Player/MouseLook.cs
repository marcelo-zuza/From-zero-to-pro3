using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    [SerializeField] float turnSpeed = 90f;
    [SerializeField] float headUpperAngleLimit = 85f;
    [SerializeField] float headLowerAngleLimit = -80f;

    // current rotation from the start
    float yaw = 0f;
    float pitch = 0f;

    // stotes the orientation of the head and body when the game is started
    Quaternion bodyStartOrientation;
    Quaternion headStartOrientation;

    // a reference to the head Object to rotateup and down
    Transform head;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        head = GetComponentInChildren<Camera>().transform;

        bodyStartOrientation = transform.localRotation;
        headStartOrientation = head.transform.localRotation;
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Mouse.current.delta.x.ReadValue() * turnSpeed * Time.deltaTime;
        float vertical = Mouse.current.delta.y.ReadValue() * turnSpeed * Time.deltaTime;

        yaw += horizontal;
        pitch -= vertical;

        pitch = Mathf.Clamp(pitch, headLowerAngleLimit, headUpperAngleLimit);

        var bodyRotation = Quaternion.AngleAxis(yaw, Vector3.up);
        var headRotation = Quaternion.AngleAxis(pitch, Vector3.right);

        transform.localRotation = bodyRotation * bodyStartOrientation;
        head.localRotation = headRotation * headStartOrientation;
    }
}
