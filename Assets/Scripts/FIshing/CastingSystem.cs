using UnityEngine;

/// <summary>
/// Handles spawning and launching the bobber. Uses controller velocity at moment
/// of cast to determine throw force - physical flick = longer cast.
/// </summary>
public class CastingSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject bobberPrefab;
    [SerializeField] private FishingRodController rod;

    [Header("Cast Parameters")]
    [SerializeField] private float minCastForce = 5f;
    [SerializeField] private float maxCastForce = 15f;
    [SerializeField] private float velocityMultiplier = 2.5f;
    [SerializeField] private float fallbackCastForce = 8f;

    public bool IsLineCast { get; private set; }
    public BobberController CurrentBobber { get; private set; }

    private Vector3 lastTipPosition;
    private Vector3 tipVelocity;

    private void Update()
    {
        if (rod != null && rod.RodTip != null)
        {
            tipVelocity = (rod.RodTip.position - lastTipPosition) / Time.deltaTime;
            lastTipPosition = rod.RodTip.position;
        }
    }

    public void TryCast(Transform rodTip)
    {
        if (IsLineCast) return;

        GameObject bobberObj = Instantiate(bobberPrefab, rodTip.position, Quaternion.identity);
        CurrentBobber = bobberObj.GetComponent<BobberController>();

        if (CurrentBobber == null)
        {
            Debug.LogError("[CastingSystem] Bobber prefab missing BobberController!");
            Destroy(bobberObj);
            return;
        }

        // Compute cast direction - forward from rod tip with slight upward arc
        Vector3 castDir = (rodTip.forward + Vector3.up * 0.5f).normalized;

        // Velocity-scaled force
        float speedMagnitude = tipVelocity.magnitude * velocityMultiplier;
        float castForce = Mathf.Clamp(speedMagnitude, minCastForce, maxCastForce);

        // Fallback if player just taps trigger without motion
        if (speedMagnitude < 0.5f) castForce = fallbackCastForce;

        Rigidbody rb = CurrentBobber.GetComponent<Rigidbody>();
        // NOTE: On Unity 2022.3, use rb.velocity instead of rb.linearVelocity
        rb.linearVelocity = castDir * castForce;

        IsLineCast = true;
        GameEvents.RaiseCastStarted();
    }

    public void ReelIn()
    {
        if (CurrentBobber != null)
        {
            Destroy(CurrentBobber.gameObject);
            CurrentBobber = null;
        }
        IsLineCast = false;
        GameEvents.RaiseLineReset();
    }
}