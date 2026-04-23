using System.Collections;
using UnityEngine;

/// <summary>
/// Attached to bobber prefab. Detects water, waits for bite, bobs visually.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class BobberController : MonoBehaviour
{
    [Header("Bite Timing")]
    [SerializeField] private float minBiteDelay = 3f;
    [SerializeField] private float maxBiteDelay = 12f;
    [SerializeField] private float biteWindow = 2f;

    [Header("Water Detection")]
    [SerializeField] private LayerMask waterLayer;
    [SerializeField] private float floatForce = 8f;
    [SerializeField] private float waterDrag = 3f;

    [Header("Visual Bob")]
    [SerializeField] private float biteBobAmplitude = 0.05f;
    [SerializeField] private float biteBobFrequency = 10f;

    private Rigidbody rb;
    private bool inWater;
    private bool biteActive;
    private Coroutine biteRoutine;
    private Vector3 restPosition;

    public bool IsBiting => biteActive;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & waterLayer) == 0) return;
        if (inWater) return;

        inWater = true;
        // NOTE: On Unity 2022.3, use rb.drag and rb.angularDrag
        rb.linearDamping = waterDrag;
        rb.angularDamping = waterDrag;

        GameEvents.RaiseBobberLanded(transform.position);
        biteRoutine = StartCoroutine(BiteRoutine());
    }

    private void FixedUpdate()
    {
        if (!inWater) return;
        rb.AddForce(Vector3.up * floatForce, ForceMode.Acceleration);
    }

    private void Update()
    {
        if (biteActive)
        {
            float offset = Mathf.Sin(Time.time * biteBobFrequency) * biteBobAmplitude;
            transform.position = restPosition + Vector3.down * Mathf.Abs(offset);
        }
    }

    private IEnumerator BiteRoutine()
    {
        float wait = Random.Range(minBiteDelay, maxBiteDelay);
        yield return new WaitForSeconds(wait);

        biteActive = true;
        restPosition = transform.position;
        GameEvents.RaiseFishBite();

        yield return new WaitForSeconds(biteWindow);

        if (biteActive)
        {
            biteActive = false;
            GameEvents.RaiseHookFailed();
        }
    }

    public void ConfirmHook()
    {
        biteActive = false;
        if (biteRoutine != null) StopCoroutine(biteRoutine);
    }
}