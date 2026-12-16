using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMover : MonoBehaviour
{
    private const string HorizontalAxis = "Horizontal";
    private const string VerticalAxis = "Vertical";

    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _rotationSpeed = 150f;

    private CharacterController _controller;

    private void Start()
    {
        _controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        float turnInput = Input.GetAxis(HorizontalAxis);
        transform.Rotate(0f, turnInput * _rotationSpeed * Time.deltaTime, 0f);

        float moveInput = Input.GetAxis(VerticalAxis);
        Vector3 moveDirection = transform.forward * moveInput;

        _controller.SimpleMove(moveDirection * _moveSpeed);
    }
}
