using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimationController : MonoBehaviour
{
    Animator anim;
    public CharacterPhysicsBody body;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void Update()
    {
        anim.SetBool("moving", body.physics.locomotionVelocity.velocity.magnitude > 0);

        if (anim.GetBool("moving"))
        {
            anim.speed = body.physics.locomotionVelocity.velocity.magnitude;
        }
        else
        {
            anim.speed = 1;
        }

        transform.rotation = Quaternion.Euler(transform.eulerAngles.x, body.physics.locomotionVelocity.velocity.x != 0 ? (body.physics.locomotionVelocity.velocity.x > 0 ? 0 : 180) : transform.eulerAngles.y, transform.eulerAngles.z);
    }
}
