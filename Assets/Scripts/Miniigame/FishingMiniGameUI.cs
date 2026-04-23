
using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Timing minigame controller. Rotating indicator must align with colored zones
/// to fill a reel meter. Streaks grant bonuses. Too many misses = fish escapes.
/// </summary>
public class FishingMinigameUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Canvas worldCanvas;
    [SerializeField] private RectTransform indicatorBar;
    [SerializeField] private Image reelMeterFill;
    [SerializeField] private Transform zoneContainer;
    [SerializeField] private Image yellowZone;
    [SerializeField] private Image greenZone;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private TMP_Text streakText;

    [Header("Input")]
    [SerializeField] private InputActionReference hitAction;

    [Header("Gameplay Tuning")]
    [SerializeField] private float perfectProgress = 0.15f;
    [SerializeField] private float goodProgress = 0.07f;
    [SerializeField] private float streakBonus = 0.5f;
    [SerializeField] private int streakThreshold = 3;
    [SerializeField] private int maxMisses = 3;
    [SerializeField] private float idleDrainPerSec = 0.02f;

    [Header("Canvas Placement")]
    [SerializeField] private float distanceFromPlayer = 1.2f;
    [SerializeField] private float heightOffset = 0.1f;

    private FishData currentFish;
    private float barAngle;
    private float reelProgress;
    private int greenStreak;
    private int missCount;
    private bool isActive;
    private float accumulatedRotation;

    private struct Zone { public float startAngle; public float endAngle; public bool isGreen; }
    private List<Zone> zones = new List<Zone>();

    private Camera playerCamera;

    private void Awake()
    {
        worldCanvas.gameObject.SetActive(false);
        playerCamera = Camera.main;
    }

    private void OnEnable()
    {
        if (hitAction != null)
        {
            hitAction.action.performed += OnHitPressed;
            hitAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (hitAction != null)
        {
            hitAction.action.performed -= OnHitPressed;
        }
    }

    public void StartMinigame(FishData fish)
    {
        currentFish = fish;
        reelProgress = 0f;
        accumulatedRotation = 0f;
        greenStreak = 0;
        missCount = 0;
        barAngle = UnityEngine.Random.Range(0f, 360f);
        isActive = true;

        GenerateZones();
        PositionCanvasInFrontOfPlayer();
        worldCanvas.gameObject.SetActive(true);
        UpdateUI();
    }

    private void GenerateZones()
    {
        zones.Clear();

        float greenSpan = currentFish.greenZoneSize * 360f;
        float yellowSpan = currentFish.yellowZoneSize * 360f;

        float greenStart = UnityEngine.Random.Range(0f, 360f);
        float greenEnd = (greenStart + greenSpan) % 360f;

        float yellowHalf = (yellowSpan - greenSpan) * 0.5f;
        float yellowStart = (greenStart - yellowHalf + 360f) % 360f;
        float yellowEnd = (greenEnd + yellowHalf) % 360f;

        zones.Add(new Zone { startAngle = greenStart, endAngle = greenEnd, isGreen = true });
        zones.Add(new Zone { startAngle = yellowStart, endAngle = yellowEnd, isGreen = false });

        ConfigureZoneImage(greenZone, greenStart, greenSpan);
        ConfigureZoneImage(yellowZone, yellowStart, yellowSpan);
    }

    private void ConfigureZoneImage(Image img, float startAngle, float span)
    {
        if (img == null) return;
        img.type = Image.Type.Filled;
        img.fillMethod = Image.FillMethod.Radial360;
        img.fillOrigin = (int)Image.Origin360.Top;
        img.fillClockwise = true;
        img.fillAmount = span / 360f;
        img.rectTransform.localEulerAngles = new Vector3(0, 0, -startAngle);
    }

    private void PositionCanvasInFrontOfPlayer()
    {
        if (playerCamera == null) playerCamera = Camera.main;
        if (playerCamera == null) return;

        Vector3 forward = playerCamera.transform.forward;
        forward.y = 0;
        forward.Normalize();

        Vector3 targetPos = playerCamera.transform.position +
                            forward * distanceFromPlayer +
                            Vector3.up * heightOffset;

        worldCanvas.transform.position = targetPos;
        worldCanvas.transform.rotation = Quaternion.LookRotation(
            worldCanvas.transform.position - playerCamera.transform.position);
    }

    private void Update()
    {
        if (!isActive) return;

        barAngle = (barAngle + currentFish.barRotationSpeed * 60f * Time.deltaTime) % 360f;
        accumulatedRotation += currentFish.barRotationSpeed * 60f * Time.deltaTime;
        if (accumulatedRotation >= 360f)
        {
            accumulatedRotation -= 360f;
            reelProgress = Mathf.Max(0f, reelProgress - 0.20f);
            ShowFeedback("TOO SLOW!", Color.red);
        }
        indicatorBar.localEulerAngles = new Vector3(0, 0, -barAngle);

        reelProgress = Mathf.Max(0f, reelProgress - idleDrainPerSec * Time.deltaTime);
        UpdateUI();

        if (playerCamera != null)
        {
            worldCanvas.transform.rotation = Quaternion.LookRotation(
                worldCanvas.transform.position - playerCamera.transform.position);
        }
    }

    private void OnHitPressed(InputAction.CallbackContext ctx)
    {
        if (!isActive) return;
        EvaluateHit();
    }

    private void EvaluateHit()
    {
        bool inGreen = false;
        bool inYellow = false;

        foreach (var zone in zones)
        {
            if (IsAngleInRange(barAngle, zone.startAngle, zone.endAngle))
            {
                if (zone.isGreen) inGreen = true;
                else inYellow = true;
            }
        }

        if (inGreen)
        {
            float gain = perfectProgress;
            greenStreak++;

            if (greenStreak >= streakThreshold)
            {
                gain += streakBonus;
                greenStreak = 0;
                ShowFeedback("STREAK BONUS!", Color.cyan);
            }
            else
            {
                ShowFeedback("PERFECT!", Color.green);
            }

            reelProgress += gain;
            missCount = 0;
        }
        else if (inYellow)
        {
            reelProgress += goodProgress;
            greenStreak = 0;
            ShowFeedback("Good", Color.yellow);
        }
        else
        {
            missCount++;
            greenStreak = 0;
            reelProgress = Mathf.Max(0f, reelProgress - 0.05f);
            ShowFeedback("Miss!", Color.red);

            if (missCount >= maxMisses)
            {
                EndMinigame(false);
                return;
            }
        }

        GenerateZones();

        if (reelProgress >= 1f)
        {
            EndMinigame(true);
        }

        UpdateUI();
        barAngle = 0f;
        accumulatedRotation = 0f;
    }

    private bool IsAngleInRange(float angle, float start, float end)
    {
        if (start <= end) return angle >= start && angle <= end;
        return angle >= start || angle <= end;
    }

    private void UpdateUI()
    {
        if (reelMeterFill != null) reelMeterFill.fillAmount = reelProgress;
        if (streakText != null)
        {
            streakText.text = greenStreak > 0 ? $"Streak x{greenStreak}" : "";
        }
    }

    private void ShowFeedback(string message, Color color)
    {
        if (feedbackText == null) return;
        feedbackText.text = message;
        feedbackText.color = color;
        StopCoroutine("FadeFeedback");
        StartCoroutine(FadeFeedback());
    }

    private IEnumerator FadeFeedback()
    {
        yield return new WaitForSeconds(0.5f);
        if (feedbackText != null) feedbackText.text = "";
    }

    private void EndMinigame(bool success)
    {
        isActive = false;
        worldCanvas.gameObject.SetActive(false);

        if (success)
        {
            FishInstance caught = new FishInstance(currentFish);
            GameEvents.RaiseFishCaught(caught);
        }
        else
        {
            GameEvents.RaiseFishLost();
        }

        GameEvents.RaiseLineReset();
    }
}