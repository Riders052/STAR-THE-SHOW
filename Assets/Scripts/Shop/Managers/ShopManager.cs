using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [SerializeField] private Canvas shop;

    public void CloseShop()
    {
        shop.gameObject.SetActive(false);
        this.gameObject.SetActive(false);
    }

    public void ActivateUI()
    {
        shop.gameObject.SetActive(true);
    }
}
