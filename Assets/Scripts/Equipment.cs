using UnityEngine;
using System.Collections;

public abstract class Equipment : MonoBehaviour
{
	Equipment equipment;
    private float _maxHealth;
    public float maxHealth
    {
        get
        {
            return _maxHealth;
        }
        set
        {
            _maxHealth = value;
        }
    }
    
    private float _health;
    public float health
    {
        get
        {
            return _health;
        }
        set
        {
            _health = value;
        }
    }

    /// <summary>
    /// Returns a value between 0 and 1.
    /// </summary>
    public float healthPercentage
    {
        get
        {
            return equipment.health / maxHealth;
        }
    }

    private bool _disabled;
    public bool disabled
    {
        get
        {
            return _disabled;
        }
        set
        {
            _disabled = value;
        }
    }

    int _detachChance = 5;
    public int detachChance
    {
        get
        {
            return _detachChance;
        }
        set
        {
            _detachChance = value % 100;
        }
    }
}
