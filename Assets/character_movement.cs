using UnityEngine;
public class Character_movement : MonoBehaviour
{
    public float speed = 6f;
    public float jumpForce = 5f;
    public float gravity = -9.81f;
    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (controller == null)
        {
            Debug.LogError("CharacterController не найден на объекте!");
        }
    }
    void Update()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;
        if (direction.magnitude >= 0.1f)
        {
            if (Camera.main != null)
            {
                Vector3 forward = Camera.main.transform.forward;
                Vector3 right = Camera.main.transform.right;
                forward.y = 0f;
                right.y = 0f;
                forward.Normalize();
                right.Normalize();
                Vector3 moveDirection = forward * direction.z + right * direction.x;
                controller.Move(moveDirection * speed * Time.deltaTime);
                transform.rotation = Quaternion.LookRotation(moveDirection);
            }
            else
            {
                Vector3 move = new Vector3(direction.x, 0f, direction.z) * speed * Time.deltaTime;
                controller.Move(move);
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}