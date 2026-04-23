using System.Collections;
using UnityEngine;

/// <summary>
/// Detects the upward "hook set" motion when a fish bites.
/// Samples controller velocity; if upward speed exceeds threshold within
/// the bite window, hook is set. Otherwise fish escapes.
/// </summary>
public class HookMechanic : MonoBehaviour
{
    [Header("Detection Parameters")]
    [Tooltip("Minimum upward velocity (m/s) required to set hook")]
    [SerializeField] private float velocityThreshold = 1.5f;
    [Tooltip("Minimum upward angle from horizontal (degrees)")]
    [SerializeField] private float angleThreshold = 30f;
    [Tooltip("How long player has to react after bite begins")]
    [SerializeField] private float reactionWindow = 1.5f;
    [Tooltip("How many samples/sec to check velocity")]
    [SerializeField] private float sampleRate = 60f;

    private Transform controllerTransform;
    private Vector3 lastPosition;
    private bool isListening;

    public void SetControllerSource(Transform controller)
    {
        controllerTransform = controller;
        if (controller != null) lastPosition = controller.position;
    }

    private void OnEnable()
    {
        GameEvents.OnFishBite += StartHookListening;
    }

    private void OnDisable()
    {
        GameEvents.OnFishBite -= StartHookListening;
    }

    private void StartHookListening()
    {
        if (isListening) return;
        if (controllerTransform == null)
        {
            Debug.LogWarning("[HookMechanic] No controller source; cannot detect hook motion.");
            return;
        }
        StartCoroutine(HookListenRoutine());
    }

    private IEnumerator HookListenRoutine()
    {
        isListening = true;
        float elapsed = 0f;
        float sampleInterval = 1f / sampleRate;
        lastPosition = controllerTransform.position;

        while (elapsed < reactionWindow)
        {
            yield return new WaitForSeconds(sampleInterval);
            elapsed += sampleInterval;

            if (controllerTransform == null) break;

            Vector3 delta = controllerTransform.position - lastPosition;
            Vector3 velocity = delta / sampleInterval;
            lastPosition = controllerTransform.position;

            float verticalSpeed = velocity.y;
            float angleFromHorizontal = Mathf.Atan2(velocity.y,
                new Vector2(velocity.x, velocity.z).magnitude) * Mathf.Rad2Deg;

            if (verticalSpeed >= velocityThreshold && angleFromHorizontal >= angleThreshold)
            {
                OnHookSuccessful();
                yield break;
            }
        }

        isListening = false;
    }

    private void OnHookSuccessful()
    {
        isListening = false;

        // NOTE: On Unity 2022.3, use FindObjectOfType instead of FindFirstObjectByType
        var bobber = FindFirstObjectByType<BobberController>();
        if (bobber != null) bobber.ConfirmHook();

        GameEvents.RaiseHookSuccess();
    }
}