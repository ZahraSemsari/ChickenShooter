
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField, Min(0f)] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private InputAction moveAction;
    private Camera mainCamera;
    private Vector2 movementInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;
    }

    private void OnEnable()
    {
        if (inputActions == null)
        {
            Debug.LogError("Player Input Actions asset is not assigned.", this);
            return;
        }

        moveAction = inputActions.FindAction("Player/Move", false);

        if (moveAction == null)
        {
            Debug.LogError("Player/Move action was not found.", this);
            return;
        }

        moveAction.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null)
            moveAction.Disable();
    }

    private void Update()
    {
        if (moveAction == null)
        {
            movementInput = Vector2.zero;
            return;
        }

        movementInput = Vector2.ClampMagnitude(
            moveAction.ReadValue<Vector2>(),
            1f
        );
    }

    private void FixedUpdate()
    {
        Vector2 targetPosition = rb.position +
            movementInput * moveSpeed * Time.fixedDeltaTime;

        targetPosition = ClampToScreenBounds(targetPosition);

        rb.MovePosition(targetPosition);
    }

    private Vector2 ClampToScreenBounds(Vector2 position)
    {
        if (mainCamera == null ||
            !mainCamera.orthographic ||
            spriteRenderer == null)
        {
            return position;
        }

        Bounds bounds = spriteRenderer.bounds;

        float halfHeight = mainCamera.orthographicSize;
        float halfWidth = halfHeight * mainCamera.aspect;

        Vector3 cameraPosition = mainCamera.transform.position;

        float minX = cameraPosition.x - halfWidth + bounds.extents.x;
        float maxX = cameraPosition.x + halfWidth - bounds.extents.x;

        float minY = cameraPosition.y - halfHeight + bounds.extents.y;
        float maxY = cameraPosition.y + halfHeight - bounds.extents.y;

        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.y = Mathf.Clamp(position.y, minY, maxY);

        return position;
    }
}
