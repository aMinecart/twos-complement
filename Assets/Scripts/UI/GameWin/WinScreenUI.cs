using UnityEngine;
using TMPro;

public class WinScreenUI : MonoBehaviour
{
    public TMP_Text timeText;

    public PlayerGameStats playerStats;

    void Start()
    {
        timeText.text = "Time: " + playerStats.time.ToString();
        playerStats.time = 0f;
    }

}
