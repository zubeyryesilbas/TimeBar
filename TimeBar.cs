using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TimerBar : MonoBehaviour
{
    public TimerBarSettings settings = new TimerBarSettings();
    
    private Canvas canvas;
    private GameObject barContainer;
    private Image backgroundImage;
    private Image fillImage;
    private Image borderImage;
    private TextMeshProUGUI timeText;
    
    private float currentTime;
    private bool isRunning;
    
    public float Progress => Mathf.Clamp01(currentTime / settings.duration);
    public bool IsRunning => isRunning;
    public float TimeRemaining => Mathf.Max(0, settings.duration - currentTime);
    public float TimeElapsed => Mathf.Min(currentTime, settings.duration);

    void Start()
    {
        CreateVisuals();
        
        if (settings.autoStart)
        {
            StartTimer();
        }
    }

    void Update()
    {
        if (isRunning)
        {
            currentTime += Time.deltaTime;
            UpdateFillVisual();
            UpdateTimeText();
            
            if (currentTime >= settings.duration)
            {
                OnTimerComplete();
            }
        }
    }

    void CreateVisuals()
    {
        // Create canvas
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("TimerBarCanvas");
            canvasObj.transform.SetParent(transform);
            canvasObj.transform.localPosition = Vector3.zero;
            
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 100;
            
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.dynamicPixelsPerUnit = 10;
            
            // Adjust canvas size
            RectTransform canvasRect = canvasObj.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(settings.barSize.x, settings.barSize.y);
            canvasRect.localScale = Vector3.one * 0.01f; // Scale down for world space
            canvasRect.localPosition = settings.barOffset;
        }
        
        // Create container
        if (barContainer == null)
        {
            barContainer = new GameObject("BarContainer");
            barContainer.transform.SetParent(canvas.transform);
            
            RectTransform containerRect = barContainer.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.5f, 0.5f);
            containerRect.anchorMax = new Vector2(0.5f, 0.5f);
            containerRect.pivot = new Vector2(0.5f, 0.5f);
            containerRect.sizeDelta = settings.barSize;
            containerRect.anchoredPosition = Vector2.zero;
        }
        
        // Create border
        if (borderImage == null)
        {
            GameObject borderObj = new GameObject("Border");
            borderObj.transform.SetParent(barContainer.transform);
            
            borderImage = borderObj.AddComponent<Image>();
            borderImage.color = settings.borderColor;
            
            RectTransform borderRect = borderObj.GetComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.sizeDelta = Vector2.zero;
            borderRect.anchoredPosition = Vector2.zero;
        }
        
        // Create background
        if (backgroundImage == null)
        {
            GameObject bgObj = new GameObject("Background");
            bgObj.transform.SetParent(barContainer.transform);
            
            backgroundImage = bgObj.AddComponent<Image>();
            backgroundImage.color = settings.backgroundColor;
            
            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = new Vector2(-settings.borderThickness * 2, -settings.borderThickness * 2);
            bgRect.anchoredPosition = Vector2.zero;
        }
        
        // Create fill
        if (fillImage == null)
        {
            GameObject fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(barContainer.transform);
            
            fillImage = fillObj.AddComponent<Image>();
            fillImage.color = settings.fillColor;
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
            
            RectTransform fillRect = fillObj.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.sizeDelta = new Vector2(-settings.borderThickness * 2, -settings.borderThickness * 2);
            fillRect.anchoredPosition = Vector2.zero;
        }
        
        // Create text
        if (timeText == null && settings.showTimeText)
        {
            GameObject textObj = new GameObject("TimeText");
            textObj.transform.SetParent(barContainer.transform);
            
            timeText = textObj.AddComponent<TextMeshProUGUI>();
            timeText.color = settings.textColor;
            timeText.fontSize = settings.fontSize;
            timeText.alignment = TextAlignmentOptions.Center;
            timeText.fontStyle = FontStyles.Bold;
            
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            textRect.anchoredPosition = Vector2.zero;
        }
        
        UpdateVisuals();
    }

    public void UpdateVisuals()
    {
        if (canvas == null)
        {
            CreateVisuals();
            return;
        }
        
        // Update canvas position and size
        RectTransform canvasRect = canvas.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(settings.barSize.x, settings.barSize.y);
        canvasRect.localPosition = settings.barOffset;
        
        // Update container size
        RectTransform containerRect = barContainer.GetComponent<RectTransform>();
        containerRect.sizeDelta = settings.barSize;
        
        // Update colors
        borderImage.color = settings.borderColor;
        backgroundImage.color = settings.backgroundColor;
        fillImage.color = settings.fillColor;
        
        // Update border thickness
        RectTransform bgRect = backgroundImage.GetComponent<RectTransform>();
        bgRect.sizeDelta = new Vector2(-settings.borderThickness * 2, -settings.borderThickness * 2);
        
        RectTransform fillRect = fillImage.GetComponent<RectTransform>();
        fillRect.sizeDelta = new Vector2(-settings.borderThickness * 2, -settings.borderThickness * 2);
        
        // Update text settings
        if (timeText != null)
        {
            timeText.gameObject.SetActive(settings.showTimeText);
            timeText.color = settings.textColor;
            timeText.fontSize = settings.fontSize;
        }
        else if (settings.showTimeText && timeText == null)
        {
            CreateVisuals();
        }
        
        UpdateFillVisual();
        UpdateTimeText();
    }

    void UpdateFillVisual()
    {
        if (fillImage != null)
        {
            // For countdown, fill decreases. For count up, fill increases.
            if (settings.direction == TimerBarSettings.TimerDirection.CountDown)
            {
                fillImage.fillAmount = 1f - Progress;
            }
            else
            {
                fillImage.fillAmount = Progress;
            }
        }
    }

    void UpdateTimeText()
    {
        if (timeText != null && settings.showTimeText)
        {
            float displayTime = settings.direction == TimerBarSettings.TimerDirection.CountDown 
                ? TimeRemaining 
                : TimeElapsed;
            
            float displayPercent = settings.direction == TimerBarSettings.TimerDirection.CountDown
                ? (1f - Progress) * 100f
                : Progress * 100f;
            
            switch (settings.textFormat)
            {
                case TimerBarSettings.TextFormat.SecondsWithDecimal:
                    timeText.text = $"{displayTime:F1}s";
                    break;
                    
                case TimerBarSettings.TextFormat.SecondsNoDecimal:
                    timeText.text = $"{Mathf.CeilToInt(displayTime)}s";
                    break;
                    
                case TimerBarSettings.TextFormat.MinutesSeconds:
                    int minutes = Mathf.FloorToInt(displayTime / 60f);
                    int seconds = Mathf.FloorToInt(displayTime % 60f);
                    timeText.text = $"{minutes}:{seconds:D2}";
                    break;
                    
                case TimerBarSettings.TextFormat.PercentageWithDecimal:
                    timeText.text = $"{displayPercent:F1}%";
                    break;
                    
                case TimerBarSettings.TextFormat.PercentageNoDecimal:
                    timeText.text = $"{Mathf.CeilToInt(displayPercent)}%";
                    break;
            }
        }
    }

    public void StartTimer()
    {
        currentTime = 0f;
        isRunning = true;
        UpdateFillVisual();
        UpdateTimeText();
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public void ResetTimer()
    {
        currentTime = 0f;
        isRunning = false;
        UpdateFillVisual();
        UpdateTimeText();
    }

    public void PauseTimer()
    {
        isRunning = false;
    }

    public void ResumeTimer()
    {
        if (currentTime < settings.duration)
        {
            isRunning = true;
        }
    }

    void OnTimerComplete()
    {
        if (settings.loop)
        {
            currentTime = 0f;
        }
        else
        {
            isRunning = false;
            currentTime = settings.duration;
        }
        
        UpdateTimeText();
        settings.onTimerComplete?.Invoke();
    }

    public void SetVisible(bool visible)
    {
        if (canvas != null)
        {
            canvas.gameObject.SetActive(visible);
        }
    }

    void OnValidate()
    {
        if (Application.isPlaying && canvas != null)
        {
            UpdateVisuals();
        }
    }

    void OnDestroy()
    {
        if (canvas != null)
        {
            Destroy(canvas.gameObject);
        }
    }
}
