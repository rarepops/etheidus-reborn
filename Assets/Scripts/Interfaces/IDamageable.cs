using UnityEngine;
using System.Collections;

public interface IDamageable
{
    void TakeDamage (GameObject source, float amount, float penetrationFactor);
}
