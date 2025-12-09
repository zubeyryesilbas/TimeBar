using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

[System.Serializable]
public class TimerBarSettings
{
    [Header("Timer Settings")]
    public float duration = 5f;
    public bool autoStart = false;
    public bool loop = false;
    public TimerDirection direction = TimerDirection.CountDown;
    
    [Header("Visual Settings")]
    public Vector2 barSize = new Vector2(200f, 30f);
    public Vector2 barOffset = new Vector2(0f, -50f);
    
    [Header("Colors")]
    public Color backgroundColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
    public Color fillColor = Color.green;
    public Color borderColor = Color.white;
    
    [Header("Border")]
    [Range(1, 10)]
    public int borderThickness = 2;
    
    [Header("Text Settings")]
    public bool showTimeText = true;
    public Color textColor = Color.white;
    public int fontSize = 18;
    public TextFormat textFormat = TextFormat.SecondsWithDecimal;
    
    [Header("Events")]
    public UnityEvent onTimerComplete;
    
    public enum TimerDirection
    {
        CountDown,  // N to 0
        CountUp     // 0 to N
    }
    
    public enum TextFormat
    {
        SecondsWithDecimal,      // 5.2s or 0.3s
        SecondsNoDecimal,        // 5s or 0s
        MinutesSeconds,          // 1:23 or 0:05
        PercentageWithDecimal,   // 75.5% or 25.5%
        PercentageNoDecimal      // 75% or 25%
    }
}
