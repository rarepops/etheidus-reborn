using UnityEngine;

[System.Serializable()]
public class CommodityC : ItemC
{
	[SerializeField()]
	protected string _containerID;
	public new GameObject container
	{
		get
		{
			return ItemDatabase.instance.FindContainer(_id, _containerID);
		}
		set
		{
			_containerID = value.name;
		}
	}

	[SerializeField()]
	protected CommodityType _commodityType;
	public CommodityType commodityType
	{
		get
		{
			if(_commodityType == CommodityType.Undefined)
			{
				Debug.LogWarning(this + " enum is Undefined.");
			}
			return _commodityType;
		}
		set
		{
			_commodityType = value;
		}
	}

	public CommodityC () : base()
	{
		if(ItemDatabase.instance!=null)
		{
			this.container = ItemDatabase.instance.FindContainer(id, "Undefined");
		}
		this.commodityType = CommodityType.Undefined;
	}

	public CommodityC (string name, int id, Sprite icon, GameObject model, float minPrice, float volume, float mass, string description, GameObject container, CommodityType commodityType)
	{
		this.container = container;
		this.commodityType = commodityType;
	}

	public CommodityC (CommodityC commodity) : base(commodity)
	{
		this.container = commodity.container;
		this.commodityType = commodity.commodityType;
	}

	public CommodityC (string[] entries, out int i) : base(entries, out i)
	{
		this.container = ItemDatabase.instance.FindContainer(this.id, entries[i++]);
		this.commodityType = (CommodityType) int.Parse(entries[i++]);
	}
}
