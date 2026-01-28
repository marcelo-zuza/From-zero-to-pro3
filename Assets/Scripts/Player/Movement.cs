using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 6f;
    [SerializeField] float jumpHeight = 2f;
    [SerializeField] float gravity = 20f;
    [Range(0, 10), SerializeField] float airControl = 5f;
    Vector3 moveDirection = Vector3.zero;
    CharacterController controller;
    public InputAction moveAction;

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable(); 
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        
    }

    void Update()
    {
        // Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));

        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        Vector3 input = new Vector3(moveInput.x, 0f, moveInput.y);
        input *= moveSpeed;
        input = transform.TransformDirection(input);
        if(controller.isGrounded)
        {
            moveDirection = input;
            if(Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                moveDirection.y = Mathf.Sqrt(2 * gravity * jumpHeight);
            }
            else
            {
                moveDirection.y = -2f;
            }
        }
        else
        {
            input.y = moveDirection.y;
            moveDirection = Vector3.Lerp(moveDirection, input, airControl * Time.deltaTime);
        }

        moveDirection.y -= gravity * Time.deltaTime;
        controller.Move(moveDirection * Time.deltaTime);
    }
}
