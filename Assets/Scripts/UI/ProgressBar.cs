using UnityEngine;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour
{
    [Header("References")]
    public Image fill;

    [Header("Core Settings")] 
    [SerializeField] private float startingTimer = 10f;
    public float target;
    public float current;
    
    [Header("Booleans")]
    public bool paused;
    public bool timerDone;

    private void Start()
    {
        SetTarget(startingTimer);
    }
    
    private void Update()
    {
        if (paused || timerDone) return;
        
        current -= Time.deltaTime;
        fill.fillAmount = current / target;

        if (current <= 0)
        {
            current = 0;
            timerDone = true;
        }
    }

    public void AddTime(float t)
    {
        current += t;
        if (current >= target) current = target;
        fill.fillAmount = current / target;
    }

    public void SetTarget(float t)
    {
        current = t;
        target = t;
        timerDone = false;
    }

    public void ResetTimer(float time)
    {
        target = time;
        current = target;
        timerDone = false;
        paused = false;
    }
}