using UnityEngine;

[RequireComponent(typeof(Animator))]
public class LocationSwitcherAnimationController : MonoBehaviour
{
    public Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void SetStageBool(bool value)
    {
        animator.SetBool("OnStage", value);
    }
}
