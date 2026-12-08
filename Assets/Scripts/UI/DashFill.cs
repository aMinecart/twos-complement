using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class DashFill : MonoBehaviour
{
    private GameObject player;
    private MovementController movController;
    private StatsManager statsManager;
    public Slider dashSlider;
    public Image fillColor;
    public TMP_Text dashCount;

    private float timeSinceDash;

    void Start()
    {
        player = PlayerReference.Instance.gameObject;
        movController = player.GetComponent<MovementController>();
        statsManager = player.GetComponent<StatsManager>();

        dashSlider.value = 1;
    }

    void Update()
    {
        int maxEnergy = statsManager.max_energy;
        int currEnergy = movController.currEnergy;
        int energyMissing = maxEnergy - currEnergy;

        float timeToNextEnergy = movController.timeToNextEnergy;
        float energyRechargeRate = statsManager.energy_regen_time;

        dashCount.text = currEnergy.ToString();

        float dashPercent =  1 - timeToNextEnergy / energyRechargeRate;

        dashSlider.value = dashPercent;

        // Debug.Log("time to next: " + timeToNextEnergy);
        // Debug.Log("curr energy: " + currEnergy);

        //Color of dash
        if(timeToNextEnergy >= energyRechargeRate - 0.6f)
        {
            fillColor.color = Color.blue;
        }
        else
        {
            fillColor.color = Color.white;
        }
    }
    
}
