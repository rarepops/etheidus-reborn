using UnityEngine;
using System.Collections;

public class Hardpoint : MonoBehaviour
{
	public SystemsManager sm;
	public GameObject equipmentPrefab;
	public bool isOccupied;
	public EquipmentType type;
	protected GameObject equipmentInstance;


	public virtual void Attach ()
	{
		if (equipmentPrefab != null && !isOccupied)
		{
			isOccupied = true;
			equipmentInstance = (GameObject) Instantiate(equipmentPrefab, transform.position, transform.rotation);
			equipmentInstance.transform.parent = transform;
			if (type == EquipmentType.Radar)
			{
				equipmentInstance.GetComponent<Radar>().sm = sm;
			}
		}
	}

	public virtual void Detach ()
	{
		if (equipmentInstance != null)
		{
			equipmentInstance.transform.parent = null;
		}
		isOccupied = false;
	}
}
