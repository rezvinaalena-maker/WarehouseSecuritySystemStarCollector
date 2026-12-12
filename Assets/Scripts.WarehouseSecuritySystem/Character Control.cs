using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Player—ontroller : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 150f;
    private CharacterController controller;
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }
    void Update()
    {
        float turnInput = Input.GetAxis("Horizontal");
        transform.Rotate(0f, turnInput * rotationSpeed * Time.deltaTime, 0f);

        float moveInput = Input.GetAxis("Vertical");
        Vector3 moveDirection = transform.forward * moveInput;
        controller.SimpleMove(moveDirection * moveSpeed);
    }

}
