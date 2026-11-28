using System.Collections;
using UnityEngine;

public abstract class Warning : MonoBehaviour
{
    public abstract IEnumerator Warn(AttackContext context);
}
