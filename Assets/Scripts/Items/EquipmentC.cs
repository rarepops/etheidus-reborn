using UnityEngine;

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

    public int _equipmentTypeID;
    public EquipmentType equipmentType
    {
        get
        {
            return (EquipmentType) _equipmentTypeID;
        }
        set
        {
            _equipmentTypeID = (int) value;
        }
    }

    public EquipmentC () : base()
    {
        this.health = 1;
        this.equipmentType = 0;
    }

    public EquipmentC (string name, int id, Sprite icon, GameObject container, GameObject model, float minPrice, float volume, float mass, string description, float health, EquipmentType equipmentType) : base(name, id, icon, container, model, minPrice, volume, mass, description)
    {
        this.health = health;
        this.equipmentType = equipmentType;
    }

    public EquipmentC (EquipmentC equipment) : base(equipment)
    {
        this.health = equipment.health;
        this.equipmentType = equipment.equipmentType;
    }

    public EquipmentC (string[] entries, out int i) : base(entries, out i)
    {
        this.health = float.Parse(entries[i++]);
        this.equipmentType = (EquipmentType) int.Parse(entries[i++]);
    }
}