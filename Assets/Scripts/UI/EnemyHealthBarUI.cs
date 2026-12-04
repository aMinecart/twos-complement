using UnityEngine;
using UnityEngine.UI; 
using TMPro;
using Unity.VisualScripting;
using System;

//healtt bar appears when the enemy takes damage 
public class EnemyHealthBarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image fill; //healthbar fill
    [SerializeField] private TMP_Text percentText; 
    [SerializeField] private GameObject healthBarRoot; 
    [SerializeField] private ProximityIcon proximityIcon; 

    [Header("Settings")]
    [SerializeField] private float smoothSpeed = 8f; 

    private HealthTracker health; 
    private bool engaged;
    private float targetFill = 1f; 
    private float displayedFill = 1f; 
    private Transform cam; 

    private void Awake()
    {
        health = GetComponentInParent<HealthTracker>(); 
        if(health == null)
        {
            Debug.LogWarning("EnemyHealthBarUI: no HealthTracker found on a parent.", this);   
        }
    }
    
    private void OnEnable()
    {
        if(health != null)
        {
            health.OnHealthChanged -= HandleHealthChanged; 
            health.OnHealthChanged += HandleHealthChanged; 
        }
    }

    private void OnDisable()
    {
        if(health != null)
        {
            health.OnHealthChanged -= HandleHealthChanged; 
        }
    }

    private void Start()
    {
        if (Camera.main != null)
        {
            cam = Camera.main.transform;
        }
        healthBarRoot.SetActive(false); 
    }

    private void HandleHealthChanged(float current, float max)
    {
        targetFill = max > 0f ? Mathf.Clamp01 (current / max) : 0f; 

        //the first time the enemy gets damage -> proxy icon goes away and health bar appears 
        if(!engaged && current < max)
        {
            Engage();
        }
        if (percentText != null)
        {
            percentText.text = Mathf.CeilToInt(current) + " / " + Mathf.CeilToInt(max);
        }

        if (fill != null)
        {
            fill.color = GetBarColor(targetFill); 
        }
    }

    private void Update()
    {
        if(!engaged || fill == null)
        {
            return; 
        }

        displayedFill = Mathf.Lerp(displayedFill, targetFill, Time.deltaTime * smoothSpeed);
        fill.fillAmount = displayedFill; 
    }

    private void LateUpdate()
    {
        if (cam != null)
        {
            transform.forward = cam.forward; 
        }
    }

    public void Engage()
    {
        if (engaged)
        {
            return;
        }
        engaged = true; 

        if(proximityIcon != null)
        {
            proximityIcon.enabled = false; //stops proxy from re-showing on icon
            if(proximityIcon.warningIcon != null)
            {
                proximityIcon.warningIcon.SetActive(false); //hides icon 
            }
        }
        healthBarRoot.SetActive(true); 
    }

    private Color32 GetBarColor(float pct)
    {
        if (pct > 0.6f)
        {
            return new Color32(34, 197, 94, 255); // healthy
        } 
        if (pct > 0.3f)
        {
            return new Color32(234, 179, 8, 255); // caution
        } 
        if (pct > 0.1f)
        {
            return new Color32(249, 115, 22, 255); // danger
        } 
        return new Color32(239, 68, 68, 255);        
    }
}
