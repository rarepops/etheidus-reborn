using UnityEngine;

public class CommodityC : ItemC
{
    public int _commodityTypeID;
    public CommodityType commodityType
    {
        get
        {
            return (CommodityType) _commodityTypeID;
        }
        set
        {
            _commodityTypeID = (int) value;
        }
    }

    public CommodityC () : base()
    {
        this.commodityType = CommodityType.Undefined;
    }

    public CommodityC (string name, int id, Sprite icon, GameObject container, GameObject model, float minPrice, float volume, float mass, string description, CommodityType commodityType)
    {
        this.commodityType = commodityType;
    }

    public CommodityC (CommodityC commodity) : base(commodity)
    {
        this.commodityType = commodity.commodityType;
    }

    public CommodityC (string[] entries, out int i) : base(entries, out i)
    {
        commodityType = (CommodityType) int.Parse(entries[i++]);
    }
}
