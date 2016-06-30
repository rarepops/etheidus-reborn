using UnityEngine;

[System.Serializable()]
public class WeaponHardpoint : Hardpoint
{
	public new WeaponC equipment;

	public WeaponType supportedWeapon;

	[Range(1, 1000)]
	public int orderNumber;

	[Range(1, 180)]
	public float maxTurretAngle;


	public override void AddEquipment (EquipmentC equipment)
	{

	}

	public override void Attach ()
	{
		
	}

	public override void Detach ()
	{
		
	}

	public override void Eject ()
	{

	}
}
