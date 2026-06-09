using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI modifierText;
    public TextMeshProUGUI timerText;

    private PlayerController player;

    void Start()
    {
        player = FindObjectOfType<PlayerController>();
        modifierText.text = "";
        timerText.text = "";
    }

    void Update()
    {
        // Update speed display
        speedText.text = "Speed: " + Mathf.Round(player.CurrentSpeed).ToString();

        // Update modifier and timer display
        if (player.ActiveModifierTime > 0)
        {
            if (player.IsSpeedBoosted)
            {
                modifierText.text = "SPEED BOOST";
                modifierText.color = Color.yellow;
            }
            else
            {
                modifierText.text = "SLOWED";
                modifierText.color = Color.cyan;
            }

            timerText.text = Mathf.Ceil(player.ActiveModifierTime).ToString() + "s";
        }
        else
        {
            modifierText.text = "";
            timerText.text = "";
        }
    }
}
