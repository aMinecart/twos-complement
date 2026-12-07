using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HeatBarUI : MonoBehaviour
{
    [Header("UI Heat Reference")]
    [SerializeField] private Image heatBarFill; 
    [SerializeField] private TMP_Text heatPercentageText; 

    [Header("Look")]
    [SerializeField] private Color coolColor = new Color(0.2f, 0.8f, 0.3f); 
    [SerializeField] private Color warmColor = new Color(0.98f, 0.8f, 0.1f); 
    [SerializeField] private Color hotColor = new Color32(239, 68, 68, 255); 
    [SerializeField] private float fillSpeed = 6f; 

    private HeatController heatController; 
    private float targetFill; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(heatBarFill != null)
        {
            heatBarFill.type = Image.Type.Filled; 
            heatBarFill.fillMethod = Image.FillMethod.Horizontal; 
            heatBarFill.fillOrigin = (int)Image.OriginHorizontal.Left; 
        }
        heatController = HeatController.Instance; 
        
        if(heatController == null)
        {
            Debug.LogWarning("HeatBarUI: HeatController not found!!!"); 
            return; 
        }

        heatController.OnHeatChanged += UpdateHeatUI; 
        UpdateHeatUI(heatController.CurrentHeat, heatController.MaxHeat); 
    }

    private void OnDestroy()
    {
        if (heatController != null)
        {
            heatController.OnHeatChanged -= UpdateHeatUI; 
        }
    }

    private void Update()
    {
        if(heatBarFill == null) return; 
        heatBarFill.fillAmount = Mathf.MoveTowards(heatBarFill.fillAmount, targetFill, fillSpeed * Time.unscaledDeltaTime);

        //green->yellow->red
        float f = heatBarFill.fillAmount; 
        heatBarFill.color = f < 0.5f ? Color.Lerp(coolColor, warmColor, f/0.5f) : Color.Lerp(warmColor, hotColor, (f-0.5f)/0.5f); 
    }
    // Update is called once per frame
    private void UpdateHeatUI(float currentHeat, float maxHeat)
    {
        targetFill = maxHeat > 0f ? Mathf.Clamp01(currentHeat / maxHeat ) : 0f; 

        if(heatPercentageText != null)
        {
            //Debug.Log(displayedPercentage.ToString() + "%");
            heatPercentageText.text = Mathf.RoundToInt(targetFill) + "%"; 
        }
    }
}
