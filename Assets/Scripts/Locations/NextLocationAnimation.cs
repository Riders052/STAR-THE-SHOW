using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class NextLocationAnimation : MonoBehaviour
{
    public LocationSwitchEventBus locationSwitchEventBus;

    Animator animator;
    LocationData location;

    public RectTransform parent;
    public AnimationCurve horizontalStretch, verticalStretch;
    public float growTime;
    
    public Location snowLocation;
    public Location fireLocation;
    public Location garageLocation;
    public Location lobbyLocation;

    public UnityEvent OnLocationRevealed;
    public UnityEvent OnStartSpinning;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void NextLocation(LocationSwitchEvent locationSwitchEvent)
    {
        if(!locationSwitchEvent.locationData.Equals(lobbyLocation.data)) StartCoroutine(NextLocationCoroutine(locationSwitchEvent));
    }

    public void OnEnable()
    {
        locationSwitchEventBus.Subscribe(NextLocation);
    }

    public void OnDisable()
    {
        locationSwitchEventBus.Unsubscribe(NextLocation);
    }
    public IEnumerator NextLocationCoroutine(LocationSwitchEvent locationSwitchEvent)
    {
        OnStartSpinning?.Invoke();

        location = locationSwitchEvent.locationData;

        if (locationSwitchEvent.locationData.name == snowLocation.data.name)   animator.SetTrigger("Snow");
        if (locationSwitchEvent.locationData.name == fireLocation.data.name)   animator.SetTrigger("Fire");
        if (locationSwitchEvent.locationData.name == garageLocation.data.name) animator.SetTrigger("Garage");

        float t = 0;
        
        parent.localScale = Vector2.zero;

        while (t <= 1)
        {
            parent.localScale = new Vector2(horizontalStretch.Evaluate(t), verticalStretch.Evaluate(t));

            t += Time.deltaTime / growTime;

            yield return new WaitForEndOfFrame();
        }

        parent.localScale = Vector2.one;

        yield return new WaitForSeconds(locationSwitchEvent.locationSwitchingData.locationSwitchDuration - growTime * 2);

        t = 1;

        while (t <= 1)
        {
            parent.localScale = new Vector2(horizontalStretch.Evaluate(t), verticalStretch.Evaluate(t));

            t -= Time.deltaTime / growTime;

            yield return new WaitForEndOfFrame();
        }

        parent.localScale = Vector2.zero;

        yield return null;
    }

    public void RevealLocation()
    {
        OnLocationRevealed?.Invoke();
    }

    public void DisplayLocationTitle(TextMeshProUGUI text)
    {
        text.text = $"'{location.name}'!";
    }
}
