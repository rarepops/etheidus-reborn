using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScrollViewItemDescription : MonoBehaviour
{
    public GameObject textArea;


    public void SetDescription (ItemC item)
    {
        string tmpString = string.Format("Name:{0}\nDescription:{1}\nMin Price:{2}\nMaxPrice:{3}\nMass:{4}\nVolume:{5}", item.itemName, item.description, item.minPrice, item.maxPrice, item.mass, item.volume);
        textArea.GetComponent<Text>().text = tmpString;
    }
}
