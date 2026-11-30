using System;
using System.Collections;
using UnityEngine;

public class OpenCloseShop : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject shop;

    public PlayerProgressConfig playerProgressConfig;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            shop.SetActive(true);
            animator.SetBool("IsOpen", true);
        }        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            animator.SetBool("IsOpen", false);
        }        
    }
}
