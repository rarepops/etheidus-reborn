using UnityEngine;

[System.Serializable()]
public class Hardpoint : MonoBehaviour
{
	public SystemsManager SM;

	public EquipmentC equipment;

	public EquipmentType supportedEquipment;

	public SizeClass maximumClass;

	protected GameObject equipmentInstance;

	public bool isOccupied
	{
		get
		{
			if (equipmentInstance != null)
			{
				return true;
			}
			return false;
		}
	}


	public bool CanAddEquipment (EquipmentC equipment)
	{
		if (equipment.sizeClass <= maximumClass)
		{
			return true;
		}
		return false;
	}

	public virtual void AddEquipment (EquipmentC equipment)
	{
		if (CanAddEquipment(equipment))
		{
			this.equipment = equipment;
		}
	}

	public virtual void Attach ()
	{

	}

	public virtual void Detach ()
	{

	}

	public virtual void Eject ()
	{

	}
}
