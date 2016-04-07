using UnityEngine;
using System.Collections;

public class WeaponHardpoint : Hardpoint
{
	[Range(1, 1000)]
	public int orderNumber;
	[Range(1, 180)]
	public float maxTurretAngle;
	public WeaponType weaponType;
	

	public override void Attach ()
	{
		if (equipmentPrefab != null && !isOccupied)
		{
			isOccupied = true;
			equipmentInstance = (GameObject) Instantiate(equipmentPrefab, transform.position, transform.rotation);
			equipmentInstance.transform.parent = transform;
			equipmentInstance.GetComponent<TurretSystemsManager>().turret.maxTurretAngle = maxTurretAngle;
            equipmentInstance.GetComponent<TurretSystemsManager>().weaponHardpoint = this;
        }
	}

	public override void Detach ()
	{
		if (equipmentInstance != null)
		{
			equipmentInstance.transform.parent = null;
            equipmentInstance.GetComponent<TurretSystemsManager>().weaponHardpoint = null;
		}
		isOccupied = false;
	}
}
