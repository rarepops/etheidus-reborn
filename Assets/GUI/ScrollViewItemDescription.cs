using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScrollViewItemDescription : MonoBehaviour
{
	public GameObject textArea;


	public void SetDescription (ItemC item)
	{
		string tmpString = string.Format("Name:{0}\nDescription:{1}\nItem Type:{2}\nMin Price:{3}\nMaxPrice:{4}\nMass:{5}\nVolume:{6}", item.name,item.description,item.type,item.minPrice,item.maxPrice,item.mass,item.volume);
		textArea.GetComponent<Text>().text = tmpString;
	}
}
