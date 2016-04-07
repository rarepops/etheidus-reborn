using UnityEngine;
using System.Collections;

public class ShotC
{
    private float _shieldDamage;
    public float shieldDamage
    {
        get
        {
            return _shieldDamage;
        }
        set
        {
            _shieldDamage = value;
        }
    }

    private float _hullDamage;
    public float hullDamage
    {
        get
        {
            return _hullDamage;
        }
        set
        {
            _hullDamage = value;
        }
    }

    private float _lifetime;
    public float lifetime
    {
        get
        {
            return _lifetime;
        }
        set
        {
            _lifetime = value;
        }
    }

    public ShotC ()
    {
        lifetime = 0;
        hullDamage = 0;
        shieldDamage = 0;
    }
}
