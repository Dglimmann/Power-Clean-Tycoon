using UnityEngine;
using UnityEngine.InputSystem;

public class SwipeCleaner : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private RevealMaskPainter painter;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private float spacing = 0.03f;
    [SerializeField] private float minMoveDistance = 0.001f;
    [SerializeField] private float goodMoveDistance = 0.12f;
    [SerializeField] private float maxFactor = 0.25f;
    private bool isPointerDown;
    private bool hasLastWorldPosition;
    private bool hasPreviousWorldPosition;
    private Vector3 lastWorldPosition;
    private Vector3 previousWorldPosition;

    private void Update()
    {
        HandleMouse();
        HandleTouch();
    }
    private void SwipeLogic(Vector3 worldPos)
    {

        if (!hasLastWorldPosition)
        {
            lastWorldPosition = worldPos;
            hasLastWorldPosition = true;
            return;
        }
        if (!hasPreviousWorldPosition)
        {
            previousWorldPosition = lastWorldPosition;
            lastWorldPosition = worldPos;
            hasPreviousWorldPosition = true;
            return;
        }
        float distance = Vector3.Distance(lastWorldPosition, worldPos);
        float rawFactor = Mathf.InverseLerp(minMoveDistance, goodMoveDistance, distance);
        float movementFactor = Mathf.SmoothStep(0f, maxFactor, rawFactor);

        Vector3 m1 = (previousWorldPosition + lastWorldPosition) * 0.5f;
        Vector3 m2 = (lastWorldPosition + worldPos) * 0.5f;

        float before = painter.CleanPercent;

        PaintBetween(m1, m2, movementFactor);

        float after = painter.CleanPercent;
        float progressDelta = after - before;

        if (progressDelta > 0f)
        {
            gameManager.OnCleaningProgress(progressDelta, after);
        }
        
        previousWorldPosition = lastWorldPosition;
        lastWorldPosition = worldPos;
    }

    private void HandleMouse()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            isPointerDown = true;
            hasLastWorldPosition = false; // Reset last paint position when starting a new swipe
            hasPreviousWorldPosition = false;
        }
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isPointerDown = false;
            hasLastWorldPosition = false; // Reset last paint position when ending swipe
            hasPreviousWorldPosition = false;
        }
        if (isPointerDown)
        {
            Vector2 screenPos = Mouse.current.position.ReadValue();
            Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10f));
            SwipeLogic(worldPos);
        }
    }

    private void HandleTouch()
    {
        if (Touchscreen.current == null)
            return;

        if (Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            isPointerDown = true;
            hasLastWorldPosition = false; // Reset last paint position when starting a new swipe
            hasPreviousWorldPosition = false;
        }
        if (Touchscreen.current.primaryTouch.press.wasReleasedThisFrame)
        {
            isPointerDown = false;
            hasLastWorldPosition = false; // Reset last paint position when ending swipe
            hasPreviousWorldPosition = false;
        }
        if (Touchscreen.current.primaryTouch.press.isPressed)
        {
            Vector2 screenPos = Touchscreen.current.primaryTouch.position.ReadValue();
            Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10f));
            SwipeLogic(worldPos);
        }
    }

    private void PaintBetween(Vector3 from, Vector3 to, float movementFactor)
    {
        float distance = Vector3.Distance(from, to);

        int steps = Mathf.CeilToInt(distance / spacing);
        steps = Mathf.Max(1, steps);

        for (int i = 0; i <= steps; i++)
        {
            float t = i / (float)steps;
            Vector3 point = Vector3.Lerp(from, to, t);
            painter.PaintWorldPosition(point, movementFactor);
        }
    }
}