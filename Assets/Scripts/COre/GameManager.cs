using UnityEngine;

/// <summary>
/// Persistent singleton. Tracks money, caught fish stats, game state.
/// Kept thin on purpose - systems own their own logic.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Player Economy")]
    [SerializeField] private int startingMoney = 0;
    public int Money { get; private set; }

    [Header("Stats")]
    public int TotalFishCaught { get; private set; }
    public int BiggestFishValue { get; private set; }

    public enum FishingState { Idle, Casting, Waiting, Biting, Hooked, Minigame, Reeling }
    public FishingState CurrentState { get; private set; } = FishingState.Idle;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        Money = startingMoney;
    }

    private void OnEnable()
    {
        GameEvents.OnCastStarted += HandleCastStarted;
        GameEvents.OnBobberLanded += HandleBobberLanded;
        GameEvents.OnFishBite += HandleFishBite;
        GameEvents.OnHookSuccess += HandleHookSuccess;
        GameEvents.OnHookFailed += HandleHookFailed;
        GameEvents.OnFishCaught += HandleFishCaught;
        GameEvents.OnFishLost += HandleFishLost;
        GameEvents.OnLineReset += HandleLineReset;
        GameEvents.OnFishSold += HandleFishSold;
    }

    private void OnDisable()
    {
        GameEvents.OnCastStarted -= HandleCastStarted;
        GameEvents.OnBobberLanded -= HandleBobberLanded;
        GameEvents.OnFishBite -= HandleFishBite;
        GameEvents.OnHookSuccess -= HandleHookSuccess;
        GameEvents.OnHookFailed -= HandleHookFailed;
        GameEvents.OnFishCaught -= HandleFishCaught;
        GameEvents.OnFishLost -= HandleFishLost;
        GameEvents.OnLineReset -= HandleLineReset;
        GameEvents.OnFishSold -= HandleFishSold;
    }

    private void HandleCastStarted() => SetState(FishingState.Casting);
    private void HandleBobberLanded(Vector3 pos) => SetState(FishingState.Waiting);
    private void HandleFishBite() => SetState(FishingState.Biting);
    private void HandleHookSuccess() => SetState(FishingState.Minigame);
    private void HandleHookFailed() => SetState(FishingState.Idle);
    private void HandleFishLost() => SetState(FishingState.Idle);
    private void HandleLineReset() => SetState(FishingState.Idle);

    public void SetState(FishingState newState)
    {
        CurrentState = newState;
    }

    private void HandleFishCaught(FishInstance fish)
    {
        TotalFishCaught++;
        int value = fish.CalculateValue();
        if (value > BiggestFishValue) BiggestFishValue = value;
        SetState(FishingState.Idle);
    }

    private void HandleFishSold(FishInstance fish, int value)
    {
        Money += value;
        GameEvents.RaiseMoneyChanged(Money);
    }

    public void AddMoney(int amount)
    {
        Money += amount;
        GameEvents.RaiseMoneyChanged(Money);
    }

    public bool SpendMoney(int amount)
    {
        if (Money < amount) return false;
        Money -= amount;
        GameEvents.RaiseMoneyChanged(Money);
        return true;
    }
}