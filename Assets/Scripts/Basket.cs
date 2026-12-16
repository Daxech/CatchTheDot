
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

public class Basket : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 12f;
    [SerializeField] private float catchRadius = 0.8f;
    [SerializeField] private Dot dot;

    private Vector2 targetPosition;
    private bool isCaught = false;
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Start()
    {
        targetPosition = transform.position;
    }

    private void Update()
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsRunning)
            return;

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            SetTarget(Mouse.current.position.ReadValue());
        }

        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            SetTarget(
                Touchscreen.current.primaryTouch.position.ReadValue()
            );
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        if (!isCaught &&
            dot != null &&
            Vector2.Distance(
                transform.position,
                dot.transform.position
            ) < catchRadius)
        {
            isCaught = true;
            GameManager.Instance.AddScore(1);
            dot.MoveToRandomPosition();

            Invoke(nameof(ResetCatch), 0.2f);
        }
    }

    private void SetTarget(Vector2 screenPosition)
    {
        if (mainCamera == null)
            return;

        float distance = Mathf.Abs(
            mainCamera.transform.position.z - transform.position.z
        );

        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(
            new Vector3(screenPosition.x, screenPosition.y, distance)
        );

        targetPosition = new Vector2(
            worldPosition.x,
            worldPosition.y
        );
    }

    private void ResetCatch()
    {
        isCaught = false;
    }
}
