using UnityEngine;

/// <summary>
/// Class that holds information about an item.
/// </summary>
public abstract class Item
{
    [SerializeField()]
    protected int _id;
    public int id
    {
        get
        {
            return _id;
        }
        set
        {
            _id = value;
        }
    }

    [SerializeField()]
    protected string _name;
    public string name
    {
        get
        {
            return _name;
        }
        set
        {
            _name = value;
        }
    }

    [SerializeField()]
    protected string _iconID;
    public Sprite icon
    {
        get
        {
            return ItemDatabase.ID.FindSprite(_id, _iconID);
        }
        set
        {
            _iconID = value.name;
        }
    }

    [SerializeField()]
    protected string _containerID;
    public GameObject container
    {
        get
        {
            return ItemDatabase.ID.FindContainer(_id, _containerID);
        }
        set
        {
            _containerID = value.name;
        }
    }

    [SerializeField()]
    protected string _modelID;
    public GameObject model
    {
        get
        {
            return ItemDatabase.ID.FindContainer(_id, _modelID);
        }
        set
        {
            _modelID = value.name;
        }
    }

    [SerializeField()]
    protected float _minPrice;
    public float minPrice
    {
        get
        {
            return _minPrice;
        }
        set
        {
            _minPrice = value;
        }
    }

    public float maxPrice
    {
        get
        {
            return _minPrice * 2.5f;
        }
    }

    [SerializeField()]
    protected float _volume;
    public float volume
    {
        get
        {
            return _volume;
        }
        set
        {
            _volume = value;
        }
    }

    [SerializeField()]
    protected float _mass;
    public float mass
    {
        get
        {
            return _mass;
        }
        set
        {
            _mass = value;
        }
    }

    public ItemType type;

    [SerializeField()]
    protected string _description;
    public string description
    {
        get
        {
            return _description;
        }
        set
        {
            _description = value;
        }
    }


    public Item ()
    {
        this.id = 0;
        this.name = "";
        this._iconID = "";
        this._containerID = "";
        this.minPrice = 0;
        this.volume = 0;
        this.mass = 0;
        this.type = ItemType.Undefined;
        this.description = "";
    }

    public Item (string name, int id, string spriteID, string containerID, float minPrice, float volume, float mass, ItemType type, string description)
    {
        this.id = id;
        this.name = name;
        this._iconID = spriteID;
        this._containerID = containerID;
        this.minPrice = minPrice;
        this.volume = volume;
        this.mass = mass;
        this.type = type;
        this.description = description;
    }

    public Item (Item item)
    {
        this.id = item.id;
        this.name = item.name;
        this._iconID = item._iconID;
        this._containerID = item._containerID;
        this.minPrice = item.minPrice;
        this.volume = item.volume;
        this.mass = item.mass;
        this.type = item.type;
        this.description = item.description;
    }
}