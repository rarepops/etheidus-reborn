using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ButtonItem : MonoBehaviour
{
	public Item item = new Item();
	private ScrollViewItemDescription svid;

	void Start ()
	{
		Button button = transform.GetComponent<Button>();
		//next, any of these will work:
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(() => {
			svid.SetDescription(item);
		});
	}

	public void Initialize ()
	{
		transform.GetChild(0).GetComponent<Text>().text = item.name;
		transform.GetChild(1).GetComponent<Image>().sprite = item.sprite;
	}

	public void Initialize (Item item, ScrollViewItemDescription svid)
	{
		this.svid = svid;
		this.item = item;
		transform.GetChild(0).GetComponent<Text>().text = item.name;
		transform.GetChild(1).GetComponent<Image>().sprite = item.sprite;
	}
}
