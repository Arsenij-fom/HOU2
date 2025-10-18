using UnityEngine;

public class Character_moving : MonoBehaviour
{
    public float moveSpeed = 20f;
    public float rotationSpeed = 20f;
    public CharacterController characterController;
    void Start()
    {
        if (characterController == null)
            characterController = GetComponent<CharacterController>();
    }
    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 move = transform.right * h + transform.forward * v;
        characterController.Move(move * moveSpeed * Time.deltaTime);
        if (move != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}