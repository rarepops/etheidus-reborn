using UnityEngine;

/// <summary>
/// Class that holds information about an item.
/// </summary>
public class Item
{
	[SerializeField()]
	private int _id;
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
	private string _name;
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
	private string _spriteID;
	public Sprite sprite
	{
		get
		{
			return ItemDatabase.ID.FindSprite(_spriteID);
		}
		set
		{
			_spriteID = value.name;
		}
	}

	[SerializeField()]
	private string _containerID;
	public GameObject container
	{
		get
		{
			return ItemDatabase.ID.FindContainer(_containerID);
		}
		set
		{
			_containerID = value.name;
		}
	}


	public GameObject model;

	[SerializeField()]
	private float _minPrice;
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

	[SerializeField()]
	private float _maxPrice;
	public float maxPrice
	{
		get
		{
			return _maxPrice;
		}
		set
		{
			_maxPrice = value;
		}
	}

	[SerializeField()]
	private float _volume;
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
	private float _mass;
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
	private string _description;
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
		this._spriteID = "";
		this._containerID = "";
		this.minPrice = 0;
		this.maxPrice = 0;
		this.volume = 0;
		this.mass = 0;
		this.type = ItemType.Undefined;
		this.description = "";
	}

	public Item (string name, int id, string spriteID, string containerID, float minPrice, float maxPrice, float volume, float mass, ItemType type, string description)
	{
		this.id = id;
		this.name = name;
		this._spriteID = spriteID;
		this._containerID = containerID;
		this.minPrice = minPrice;
		this.maxPrice = maxPrice;
		this.volume = volume;
		this.mass = mass;
		this.type = type;
		this.description = description;
	}

	public Item (Item item)
	{
		this.id = item.id;
		this.name = item.name;
		this._spriteID = item._spriteID;
		this._containerID = item._containerID;
		this.minPrice = item.minPrice;
		this.maxPrice = item.maxPrice;
		this.volume = item.volume;
		this.mass = item.mass;
		this.type = item.type;
		this.description = item.description;
	}
}