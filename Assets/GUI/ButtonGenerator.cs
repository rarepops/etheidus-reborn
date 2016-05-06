using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ButtonGenerator : MonoBehaviour
{
	public ScrollViewItemDescription svid;

	void Start ()
	{
		int i = 1;
		foreach (Transform child in transform)
		{
            CommodityC tmpCommodity = (CommodityC) ItemDatabase.instance.FindItem(i++);
            if(tmpCommodity != null)
            {
                child.GetComponent<ButtonItem>().Initialize(tmpCommodity, svid);
            }
		}
	}
}
