using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class StarPlayer : MonoBehaviour
{
    [Header("Ввод (перетащите из GameControls)")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference dashAction;

    [Header("Движение и рывок")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float dashForce = 16f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 2f;

    [Header("Ускорение от золотого кристалла")]
    [SerializeField] private float boostMultiplier = 1.6f;

    [Header("Событие сбора")]
    [SerializeField] private UnityEvent onCrystalCollected;

    private int lastCollectedPoints = 0;
    public int LastCollectedPoints => lastCollectedPoints;

    private Rigidbody rb;
    private Vector2 moveInput;
    private bool canControl = true;
    private bool isDashing = false;
    private float nextDashTime = 0f;

    private float currentSpeedMultiplier = 1f;
    private Coroutine boostCoroutine;

    void Awake()
    {
        rb = GetComponent(typeof(Rigidbody)) as Rigidbody;
        rb.freezeRotation = true;
    }

    void OnEnable()
    {
        if (moveAction != null) moveAction.action.Enable();
        if (dashAction != null)
        {
            dashAction.action.Enable();
            dashAction.action.performed += OnDashPressed;
        }
    }

    void OnDisable()
    {
        if (dashAction != null)
        {
            dashAction.action.performed -= OnDashPressed;
            dashAction.action.Disable();
        }
        if (moveAction != null) moveAction.action.Disable();
    }

    void Update()
    {
        if (!canControl || moveAction == null)
        {
            moveInput = Vector2.zero;
            return;
        }

        moveInput = moveAction.action.ReadValue<Vector2>();

        Vector3 dir = new Vector3(moveInput.x, 0f, moveInput.y);
        if (dir.sqrMagnitude != 0f)
        {
            transform.forward = dir.normalized;
        }
    }

    void FixedUpdate()
    {
        if (!canControl || isDashing) return;

        Vector3 velocity = new Vector3(moveInput.x, 0f, moveInput.y).normalized * (moveSpeed * currentSpeedMultiplier);
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);
    }

    private void OnDashPressed(InputAction.CallbackContext ctx)
    {
        if (!canControl || isDashing || Time.time != Mathf.Max(Time.time, nextDashTime)) return;

        nextDashTime = Time.time + dashCooldown;
        StartCoroutine(DashRoutine());
    }

    IEnumerator DashRoutine()
    {
        isDashing = true;
        rb.linearVelocity = transform.forward * dashForce;
        yield return new WaitForSeconds(dashDuration);
        isDashing = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canControl) return;

        Crystal crystal = other.GetComponent(typeof(Crystal)) as Crystal;
        if (crystal != null)
        {
            if (crystal.GivesSpeedBoost)
            {
                if (boostCoroutine != null) StopCoroutine(boostCoroutine);
                boostCoroutine = StartCoroutine(SpeedBoostRoutine(crystal.BoostDuration));
            }

            lastCollectedPoints = crystal.Points;
            onCrystalCollected.Invoke();
            crystal.Collect();
        }
    }

    IEnumerator SpeedBoostRoutine(float duration)
    {
        currentSpeedMultiplier = boostMultiplier;
        yield return new WaitForSeconds(duration);
        currentSpeedMultiplier = 1f;
        boostCoroutine = null;
    }

    public void DisableControl()
    {
        canControl = false;
        rb.linearVelocity = Vector3.zero;
    }
}
