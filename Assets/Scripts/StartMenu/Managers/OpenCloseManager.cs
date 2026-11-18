using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OpenCloseManager : MonoBehaviour
{
    [SerializeField] private Image dark, backgroundImage;

    private float darkTime = 1f;

    public IEnumerator Dark(GameObject link1, GameObject link2, Color newColor)
    {
        Debug.Log("Dark");
        float time = 0f;
        Color color = dark.color;

        while (time < darkTime)
        {
            time += Time.deltaTime;
            color.a = Mathf.Lerp(0f, 1f, time / darkTime);
            dark.color = color;
            yield return null;
        }

        color.a = 1f;
        dark.color = color;

        link1.SetActive(false);
        link2.SetActive(true);

        backgroundImage.color = newColor;

        StartCoroutine(StopDark());
    }

    private IEnumerator StopDark()
    {
        float time = 0f;
        Color color = dark.color;

        while (time < darkTime)
        {
            time += Time.deltaTime;
            color.a = Mathf.Lerp(1f, 0f, time / darkTime);
            dark.color = color;
            yield return null;
        }

        color.a = 0f;
        dark.color = color;
    }
}
