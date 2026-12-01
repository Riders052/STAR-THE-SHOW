using UnityEngine;

[RequireComponent(typeof(CharacterPhysicsBody))]
public class PointInDirectionOfMotion : MonoBehaviour
{
    CharacterPhysicsBody characterPhysicsBody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        characterPhysicsBody = GetComponent<CharacterPhysicsBody>();
    }

    // Update is called once per frame
    void Update()
    {
        if(characterPhysicsBody.physics.finalVelocity.magnitude != 0) transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(characterPhysicsBody.physics.finalVelocity.y, characterPhysicsBody.physics.finalVelocity.x) * Mathf.Rad2Deg);
    }
}
