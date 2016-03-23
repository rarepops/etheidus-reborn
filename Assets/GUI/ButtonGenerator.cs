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
			Item tmpItem = ItemDatabase.ID.GetItem(i++);
			child.GetComponent<ButtonItem>().Initialize(tmpItem,svid);
		}
	}
}
