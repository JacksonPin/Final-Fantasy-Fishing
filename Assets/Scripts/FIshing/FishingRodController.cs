using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.InputSystem;

/// <summary>
/// Sits on the fishing rod prefab. Manages grab state, rod tip tracking,
/// and delegates to CastingSystem + HookMechanic.
/// </summary>
[RequireComponent(typeof(XRGrabInteractable))]
public class FishingRodController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform rodTip;
    [SerializeField] private CastingSystem castingSystem;
    [SerializeField] private HookMechanic hookMechanic;
    [SerializeField] private LineRenderer fishingLine;

    [Header("Input")]
    [SerializeField] private InputActionReference castAction;
    [SerializeField] private InputActionReference reelAction;

    private XRGrabInteractable grabInteractable;
    private UnityEngine.XR.Interaction.Toolkit.Interactors.IXRSelectInteractor currentInteractor;
    public bool IsGrabbed { get; private set; }
    public Transform RodTip => rodTip;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    private void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnGrabbed);
        grabInteractable.selectExited.AddListener(OnReleased);

        if (castAction != null)
        {
            castAction.action.performed += OnCastPressed;
            castAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrabbed);
        grabInteractable.selectExited.RemoveListener(OnReleased);

        if (castAction != null)
        {
            castAction.action.performed -= OnCastPressed;
        }
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        IsGrabbed = true;
        currentInteractor = args.interactorObject;

        if (currentInteractor is UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor baseInteractor)
        {
            hookMechanic.SetControllerSource(baseInteractor.transform);
        }
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        IsGrabbed = false;
        currentInteractor = null;
        hookMechanic.SetControllerSource(null);

        if (castingSystem.IsLineCast)
        {
            castingSystem.ReelIn();
        }
    }

    private void OnCastPressed(InputAction.CallbackContext ctx)
    {
        if (!IsGrabbed) return;
        if (castingSystem.IsLineCast) return;
        if (GameManager.Instance.CurrentState != GameManager.FishingState.Idle) return;

        castingSystem.TryCast(rodTip);
    }

    private void LateUpdate()
    {
        UpdateFishingLine();
    }

    private void UpdateFishingLine()
    {
        if (fishingLine == null) return;

        if (castingSystem.IsLineCast && castingSystem.CurrentBobber != null)
        {
            fishingLine.enabled = true;
            fishingLine.SetPosition(0, rodTip.position);
            fishingLine.SetPosition(1, castingSystem.CurrentBobber.transform.position);
        }
        else
        {
            fishingLine.enabled = false;
        }
    }
}