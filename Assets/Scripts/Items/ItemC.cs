using UnityEngine;

public abstract class ItemC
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
            return ItemDatabase.ID.FindIcon(_id, _iconID);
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


    public ItemC ()
    {
        this.id = 0;
        this.name = "";
        this.icon = ItemDatabase.ID.FindIcon(id, "Undefined");
        this.container = ItemDatabase.ID.FindContainer(id, "Undefined");
        this.minPrice = 0;
        this.volume = 0;
        this.mass = 0;
        this.description = "";
    }

    public ItemC (string name, int id, Sprite icon, GameObject container, GameObject model, float minPrice, float volume, float mass, string description)
    {
        this.id = id;
        this.name = name;
        this.icon = icon;
        this.container = container;
        this.model = model;
        this.minPrice = minPrice;
        this.volume = volume;
        this.mass = mass;
        this.description = description;
    }

    public ItemC (ItemC item)
    {
        this.id = item.id;
        this.name = item.name;
        this.icon = item.icon;
        this.container = item.container;
        this.model = item.model;
        this.minPrice = item.minPrice;
        this.volume = item.volume;
        this.mass = item.mass;
        this.description = item.description;
    }

    public ItemC (string[] entries, out int i)
    {
        i = 0;
        this.id = int.Parse(entries[i++]);
        this.name = entries[i++];
        this.icon = ItemDatabase.ID.FindIcon(this.id, entries[i++]);
        this.model = ItemDatabase.ID.FindModel(this.id, entries[i++]);
        this.container = ItemDatabase.ID.FindContainer(this.id, entries[i++]);
        this.minPrice = float.Parse(entries[i++]);
        this.volume = float.Parse(entries[i++]);
        this.mass = float.Parse(entries[i++]);
        this.description = entries[i++];
    }
}