using TMPro;
using UnityEngine;

public class TutorialTextChanger : MonoBehaviour
{
    public TMP_Text tmp_text;
    public string text;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(other.name);
        if(other.CompareTag("Player"))
        {
            tmp_text.text = text;
        }
    }
}
