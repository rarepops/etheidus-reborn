using UnityEngine;
using System.Collections;

public abstract class EquipmentC : ItemC
{
    [SerializeField()]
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

    public EquipmentC () :base()
    {
        health = 1;
    }

    public EquipmentC (string name, int id,Sprite icon,GameObject container,GameObject model,float minPrice,float volume,float mass,ItemType type,string description,float health):base(name,id,icon,container,model,minPrice,volume,mass,type,description)
    {
        this.health = health;
    }

    public EquipmentC (EquipmentC equipment):base(equipment)
    {
        this.health = equipment.health;
    }
}