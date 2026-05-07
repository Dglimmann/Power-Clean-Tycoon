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
    private Vector3 lastWorldPosition;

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

            PaintAndReward(worldPos, worldPos, maxFactor);
            return;
        }

        float distance = Vector3.Distance(lastWorldPosition, worldPos);
        float rawFactor = Mathf.InverseLerp(minMoveDistance, goodMoveDistance, distance);
        float movementFactor = Mathf.SmoothStep(0f, maxFactor, rawFactor);

        PaintAndReward(lastWorldPosition, worldPos, movementFactor);

        lastWorldPosition = worldPos;
    }
    private void PaintAndReward(Vector3 from, Vector3 to, float movementFactor)
    {
        float before = painter.CleanPercent;

        PaintBetween(from, to, movementFactor);

        float after = painter.CleanPercent;
        float progressDelta = after - before;

        if (progressDelta > 0f)
        {
            gameManager.OnCleaningProgress(progressDelta, after);
        }
    }
    
    private void HandleMouse()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            StartPointer();
        }
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            EndPointer();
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
            StartPointer();
        }
        if (Touchscreen.current.primaryTouch.press.wasReleasedThisFrame)
        {
            EndPointer();
        }
        if (Touchscreen.current.primaryTouch.press.isPressed)
        {
            Vector2 screenPos = Touchscreen.current.primaryTouch.position.ReadValue();
            Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10f));
            SwipeLogic(worldPos);
        }
    }

    private void StartPointer()
    {
        isPointerDown = true;
        hasLastWorldPosition = false;
    }

    private void EndPointer()
    {
        isPointerDown = false;
        hasLastWorldPosition = false;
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