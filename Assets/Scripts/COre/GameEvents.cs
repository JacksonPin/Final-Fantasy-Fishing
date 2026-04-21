using System;
using UnityEngine;

/// <summary>
/// Static event bus for decoupled system communication.
/// Any system can subscribe/raise without direct references.
/// </summary>
public static class GameEvents
{
    // Fishing flow events
    public static event Action OnCastStarted;
    public static event Action<Vector3> OnBobberLanded;     // position in water
    public static event Action OnFishBite;                  // fish is nibbling
    public static event Action OnHookSuccess;               // player yanked in time
    public static event Action OnHookFailed;                // fish escaped
    public static event Action<FishInstance> OnFishCaught;  // minigame won
    public static event Action OnFishLost;                  // minigame failed
    public static event Action OnLineReset;                 // ready to cast again

    // Economy events
    public static event Action<FishInstance, int> OnFishSold; // fish + money gained
    public static event Action<int> OnMoneyChanged;

    // --- Raise methods (keeps call sites clean) ---
    public static void RaiseCastStarted() => OnCastStarted?.Invoke();
    public static void RaiseBobberLanded(Vector3 pos) => OnBobberLanded?.Invoke(pos);
    public static void RaiseFishBite() => OnFishBite?.Invoke();
    public static void RaiseHookSuccess() => OnHookSuccess?.Invoke();
    public static void RaiseHookFailed() => OnHookFailed?.Invoke();
    public static void RaiseFishCaught(FishInstance fish) => OnFishCaught?.Invoke(fish);
    public static void RaiseFishLost() => OnFishLost?.Invoke();
    public static void RaiseLineReset() => OnLineReset?.Invoke();
    public static void RaiseFishSold(FishInstance fish, int value)
    {
        OnFishSold?.Invoke(fish, value);
    }
    public static void RaiseMoneyChanged(int newTotal) => OnMoneyChanged?.Invoke(newTotal);
}