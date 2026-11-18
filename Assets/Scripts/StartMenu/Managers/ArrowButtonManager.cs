using UnityEngine;
using UnityEngine.EventSystems;

public class ArrowButtonManager : MonoBehaviour, IPointerUpHandler, IPointerDownHandler
{
    [SerializeField] private Canvas settings;

    private int index = 0;

    private bool isPlus = true, isPressed = false, isHolding = false;

    private float constTime = 0.8f, time = 0.8f;
    private float holdingDelay = 0.5f, holding = 0f;


    private void Update()
    {
        if (isPressed)
        {
            holding += Time.deltaTime;

            if(holding >= holdingDelay)
            {
                isHolding = true;
            }

            if (isHolding)
            {
                settings.GetComponent<Settings>().StartChangeValue(index, isPlus, time);
                Debug.Log("Зажата");
                if (time - 0.1f > 0)
                {
                    time -= 0.1f;
                }
            }
        }
    }

    public void OnPointerDown(PointerEventData pointerEventData)
    {
        isPressed = true;
        time = constTime;
        isHolding = false;
        holding = 0f;

        GetInfo();
        Debug.Log("Нажата");
        settings.GetComponent<Settings>().StartChangeValue(index, isPlus, time);
        isPressed = true;
    }

    public void OnPointerUp(PointerEventData pointerEventData)
    {
        isPressed = false;
        time = constTime;
        isHolding= false;
        holding = 0f;

        settings.GetComponent<Settings>().StopChangeValue();
    }

    private void GetInfo()
    {
        string name = this.gameObject.name;

        switch (name)
        {
            case "DownOV":
                index = 0;
                isPlus = false;
                break;
            case "UpOV":
                index = 0;
                isPlus = true;
                break;
            case "DownM":
                index = 1;
                isPlus = false;
                break;
            case "UpM":
                index = 1;
                isPlus = true;
                break;
            case "DownE":
                index = 2;
                isPlus = false;
                break;
            case "UpE":
                index = 2;
                isPlus = true;
                break;
            case "DownB":
                index = 3;
                isPlus = false;
                break;
            case "UpB":
                index = 3;
                isPlus = true;
                break;

        }
    }
}
