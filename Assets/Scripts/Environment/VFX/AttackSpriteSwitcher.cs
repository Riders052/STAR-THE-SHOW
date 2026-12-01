using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AttackSpriteSwitcher : MonoBehaviour
{

    SpriteRenderer spriteRenderer;

    public enum AttackType
    {
        STRAIGHT,
        SEEKER,
        HAZARD
    }


    public GameState gameState;
    public AttackType attackType;

    public float cycleThroughSpritesheetInSeconds=1;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(RotateThroughSpriteSheet());
    }

    public IEnumerator RotateThroughSpriteSheet()
    {
        int spriteIndex = 0;

        while (true)
        {
            switch (attackType)
            {
                case AttackType.STRAIGHT:
                    spriteRenderer.sprite = gameState.location.bulletStraightSprite[spriteIndex % gameState.location.bulletStraightSprite.Length];
                    yield return new WaitForSeconds(cycleThroughSpritesheetInSeconds / gameState.location.bulletStraightSprite.Length);
                    break;

                case AttackType.SEEKER:
                    spriteRenderer.sprite = gameState.location.bulletSeekerSprite[spriteIndex % gameState.location.bulletSeekerSprite.Length];
                    yield return new WaitForSeconds(cycleThroughSpritesheetInSeconds / gameState.location.bulletSeekerSprite.Length);
                    break;

                case AttackType.HAZARD:
                    spriteRenderer.sprite = gameState.location.hazardSprite[spriteIndex % gameState.location.hazardSprite.Length];
                    yield return new WaitForSeconds(cycleThroughSpritesheetInSeconds / gameState.location.hazardSprite.Length);
                    break;
            }

            spriteIndex++;
        }
    }
}
