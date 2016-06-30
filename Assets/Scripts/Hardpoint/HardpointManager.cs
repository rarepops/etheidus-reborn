using UnityEngine;
using System.Collections.Generic;

[System.Serializable()]
public class HardpointManager : MonoBehaviour
{
	public SystemsManager SM;
	public List<WeaponHardpoint> weaponHardpointList;
	public Hardpoint radar;
	public Hardpoint shield;


	void Awake ()
	{
		BuildHardpointList();
		AttachHardpoints();
	}

	public void BuildHardpointList ()
	{
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform tmpChild = transform.GetChild(i);
			WeaponHardpoint tmpWH = tmpChild.GetComponent<WeaponHardpoint>();
			if (tmpWH != null)
			{
				weaponHardpointList.Add(tmpWH);
				tmpWH.SM = SM;
			}
			else
			{
				Hardpoint tmpH = tmpChild.GetComponent<Hardpoint>();
				if (tmpH != null)
				{
					if (tmpH.supportedEquipment == EquipmentType.Shield)
					{
						shield = tmpH;
						shield.SM = SM;
					}
					else
					{
						if (tmpH.supportedEquipment == EquipmentType.Radar)
						{
							radar = tmpH;
							radar.SM = SM;
						}
					}
				}
			}
		}
		// TODO SORT BY orderNumber
	}

	public void AttachHardpoints ()
	{
		foreach (WeaponHardpoint wh in weaponHardpointList)
		{
			wh.Attach();
		}
		shield.Attach();
		radar.Attach();
	}
}