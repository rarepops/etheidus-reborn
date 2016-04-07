using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ButtonItem : MonoBehaviour
{
    public CommodityC commodity = new CommodityC();
    private ScrollViewItemDescription svid;

    void Start ()
    {
        Button button = transform.GetComponent<Button>();
        //next, any of these will work:
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            svid.SetDescription(commodity);
        });
    }

    public void Initialize ()
    {
        transform.GetChild(0).GetComponent<Text>().text = commodity.name;
        transform.GetChild(1).GetComponent<Image>().sprite = commodity.icon;
    }

    public void Initialize (CommodityC commodity, ScrollViewItemDescription svid)
    {
        this.svid = svid;
        this.commodity = commodity;
        transform.GetChild(0).GetComponent<Text>().text = commodity.name;
        transform.GetChild(1).GetComponent<Image>().sprite = commodity.icon;
    }
}
