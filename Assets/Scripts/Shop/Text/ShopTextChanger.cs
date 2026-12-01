using TMPro;
using UnityEngine;

public class ShopTextChanger : MonoBehaviour
{
    [SerializeField] TMP_Text tmp_text;

    public void ChangeText(string text)
    {
        tmp_text.text = text;
    }

    public void DebugText(string text)
    {
        Debug.Log(text);
    }
}
