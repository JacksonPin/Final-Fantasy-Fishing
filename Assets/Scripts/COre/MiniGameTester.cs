using UnityEngine;

/// <summary>
/// TEMPORARY: Fires the minigame on Play for isolated testing.
/// Delete this script after Section 9 (FishSpawner) is working.
/// </summary>
public class MinigameTester : MonoBehaviour
{
    [Tooltip("Which fish to test the minigame with")]
    [SerializeField] private FishData testFish;

    [Tooltip("How long to wait before auto-starting (so you can get the headset on)")]
    [SerializeField] private float startDelay = 2f;

    private void Start()
    {
        if (testFish == null)
        {
            Debug.LogError("[MinigameTester] No test fish assigned! Drag a Fish asset into the Test Fish field.");
            return;
        }

        Invoke(nameof(LaunchMinigame), startDelay);
    }

    private void LaunchMinigame()
    {
        FishingMinigameUI ui = FindFirstObjectByType<FishingMinigameUI>(FindObjectsInactive.Include);
        if (ui == null)
        {
            Debug.LogError("[MinigameTester] No FishingMinigameUI found in scene!");
            return;
        }

        Debug.Log($"[MinigameTester] Starting minigame with {testFish.fishName}");
        ui.StartMinigame(testFish);
    }
}