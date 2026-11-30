using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class CoinCounter : MonoBehaviour
{
    public PlayerProgressConfig playerProgress;

    TextMeshProUGUI text;

    void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        text.text = playerProgress.playerProgress.coins.ToString();
    }
}
