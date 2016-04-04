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
            Commodity tmpCommodity = (Commodity)ItemDatabase.ID.FindItem(i++);
            if(tmpCommodity != null)
            {
                child.GetComponent<ButtonItem>().Initialize(tmpCommodity, svid);
            }
		}
	}
}
