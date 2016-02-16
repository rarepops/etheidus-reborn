using UnityEngine;
using System.Collections.Generic;

public class HardpointManager : MonoBehaviour
{
	public SystemsManager sm;
	public List<WeaponHardpoint> weaponHardpointList;
	public List<Hardpoint> expansionModuleList;
	public Hardpoint radar;
	public Hardpoint shield;
	public Hardpoint afterburner;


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
				tmpWH.sm = sm;
			}
			else
			{
				Hardpoint tmpH = tmpChild.GetComponent<Hardpoint>();
				if (tmpH != null)
				{
					if (tmpH.type == HardpointType.Radar)
					{
						radar = tmpH;
						radar.sm = sm;
					}
					else
					{
						if (tmpH.type == HardpointType.Shield)
						{
							shield = tmpH;
							shield.sm = sm;
						}
						else
						{
							if (tmpH.type == HardpointType.Afterburner)
							{
								afterburner = tmpH;
								afterburner.sm = sm;
							}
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
		radar.Attach();
	}
}