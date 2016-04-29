using UnityEngine;
using System.Collections.Generic;
using System.IO;

/// <summary>
/// Class that manages items.
/// </summary>
public class ItemDatabase : MonoBehaviour
{
    public static ItemDatabase ID;

    private Dictionary<int, ItemC> items = new Dictionary<int, ItemC>();
    private Dictionary<string, Sprite> icons = new Dictionary<string, Sprite>();
    private Dictionary<string, GameObject> models = new Dictionary<string, GameObject>();
    private Dictionary<string, GameObject> containers = new Dictionary<string, GameObject>();

    private string textDatabaseLocation = "Text/Items/";
    private string prefabDatabaseLocation = "Prefabs/Items/";

    private string[] prefabsToLoad = { "Containers", "Models" };
    private string[] textToLoad = { "Commodities", "Weapons" };


    void Awake ()
    {
        if(ID != null)
        {
            Destroy(ID);
        }
        else
        {
            ID = this;
        }
        DontDestroyOnLoad(this);

        Initialize();
    }

    private void Initialize ()
    {
        items.Clear();
        icons.Clear();
        models.Clear();
        containers.Clear();

        LoadIcons();

        for(int i = 0; i < prefabsToLoad.Length; i++)
        {
            LoadPrefabs(prefabsToLoad[i]);
        }
        for(int i = 0; i < textToLoad.Length; i++)
        {
            LoadFromText(textToLoad[i]);
        }
    }

    public bool ContainsItem (int itemID)
    {
        if(items.ContainsKey(itemID))
        {
            return true;
        }
        return false;
    }

    public ItemC FindItem (int itemID)
    {
        if(items.ContainsKey(itemID))
        {
            return items[itemID];
        }
        Debug.LogWarning("The item with the ID '" + itemID + "' does not exist.");
        return null;
    }

    public Sprite FindIcon (int itemID, string iconID)
    {
        if(icons.ContainsKey(iconID))
        {
            return icons[iconID];
        }
        Debug.LogWarning("The item with the ID '" + itemID + "' with the icon '" + iconID + "' does not have a sprite.");
        return icons["Unassigned"];
    }

    public GameObject FindContainer (int itemID, string containerID)
    {
        if(containers.ContainsKey(containerID))
        {
            return containers[containerID];
        }
        Debug.LogWarning("The item with the ID '" + itemID + "' with the container '" + containerID + "' does not have a container prefab.");
        return containers["Unassigned"];
    }

    public GameObject FindModel (int itemID, string modelID)
    {
        if(models.ContainsKey(modelID))
        {
            return models[modelID];
        }
        Debug.LogWarning("The item with the ID '" + itemID + "' with the model '" + modelID + "' does not have a model prefab.");
        return models["Unassigned"];
    }

    private void LoadIcons ()
    {
        Sprite[] tmpIcons = Resources.LoadAll<Sprite>("Sprites/Items");
        foreach(Sprite icon in tmpIcons)
        {
            icons.Add(icon.name, icon);
        }
    }

    private void LoadPrefabs (string toLoad)
    {
        GameObject[] tmpPrefabs = Resources.LoadAll<GameObject>(prefabDatabaseLocation + toLoad);
        foreach(GameObject prefab in tmpPrefabs)
        {
            switch(toLoad)
            {
                case "Containers":
                {
                    containers.Add(prefab.name, prefab);
                    break;
                }
                case "Models":
                {
                    models.Add(prefab.name, prefab);
                    break;
                }
                default:
                {
                    Debug.LogError("Unknown prefab: " + toLoad);
                    break;
                }
            }
        }
    }

    //private void LoadContainers ()
    //{
    //    GameObject[] tmpContainers = Resources.LoadAll<GameObject>("Prefabs/Items/Containers");
    //    foreach(GameObject container in tmpContainers)
    //    {
    //        containers.Add(container.name, container);
    //    }
    //}

    //private void LoadModels ()
    //{
    //    GameObject[] tmpModels = Resources.LoadAll<GameObject>("Prefabs/Items/Models");
    //    foreach(GameObject model in tmpModels)
    //    {
    //        models.Add(model.name, model);
    //    }
    //}

    //private void LoadCommodities ()
    //{
    //    TextAsset file = (TextAsset) Resources.Load("Text/Items/Commodities");
    //    if(file != null)
    //    {
    //        StringReader theReader = new StringReader(file.text);
    //        int fields = theReader.ReadLine().Split('|').Length;
    //        int n = 1;
    //        do
    //        {
    //            string line;
    //            CommodityC tmpCommodity = new CommodityC();

    //            line = theReader.ReadLine();
    //            string[] entries = line.Split('|');
    //            if(entries[0] == "EOF")
    //            {
    //                break;
    //            }

    //            if(entries.Length == fields)
    //            {
    //                int i = 0;
    //                tmpCommodity.id = int.Parse(entries[i++]);
    //                if(!ContainsItem(tmpCommodity.id))
    //                {
    //                    tmpCommodity.name = entries[i++];
    //                    tmpCommodity.icon = FindIcon(tmpCommodity.id, entries[i++]);
    //                    tmpCommodity.model = FindModel(tmpCommodity.id, entries[i++]);
    //                    tmpCommodity.container = FindContainer(tmpCommodity.id, entries[i++]);
    //                    tmpCommodity.minPrice = float.Parse(entries[i++]);
    //                    tmpCommodity.volume = float.Parse(entries[i++]);
    //                    tmpCommodity.mass = float.Parse(entries[i++]);
    //                    tmpCommodity.description = RemoveTabs(entries[i]);

    //                    items.Add(tmpCommodity.id, tmpCommodity);
    //                }
    //                else
    //                {
    //                    Debug.LogError("The item dictionary already contains an item with the ID '" + tmpCommodity.id + "' - LoadCommodity().");
    //                }
    //            }
    //            else
    //            {
    //                Debug.LogError("Commodities.txt compromised at line " + n + ".");
    //            }
    //            n++;
    //        } while(true);
    //        theReader.Close();
    //    }
    //    else
    //    {
    //        Debug.LogError("Commodities.txt was not loaded successfully!");
    //    }
    //}

    private void LoadFromText (string toLoad)
    {
        TextAsset file = (TextAsset) Resources.Load(textDatabaseLocation + toLoad);
        if(file != null)
        {
            StringReader theReader = new StringReader(file.text);
            int fields = theReader.ReadLine().Split('|').Length;
            int n = 1;
            do
            {
                string line;

                line = RemoveTabs(theReader.ReadLine());
                string[] entries = line.Split('|');
                if(entries[0] == "EOF")
                {
                    break;
                }

                if(entries.Length == fields)
                {
                    int i = 0;
                    switch(toLoad)
                    {
                        case "Commodity":
                        {
                            AddItem( new CommodityC(entries, out i));
                            break;
                        }
                        case "Weapons":
                        {
                            AddItem( new CommodityC(entries, out i));
                            break;
                        }
                        default:
                        {
                            Debug.LogError(" ");
                            break;
                        }
                    }
                }
                else
                {
                    Debug.LogError(toLoad + ".txt compromised at line " + n + ".");
                }
                n++;
            } while(true);
            theReader.Close();
        }
        else
        {
            Debug.LogError(toLoad + ".txt was not loaded successfully!");
        }
    }

    //private CommodityC ProcessCommodity (string[] entries)
    //{
    //    CommodityC tmpCommodity = new CommodityC();
    //    int i = 0;

    //    tmpCommodity.id = int.Parse(entries[i++]);
    //    tmpCommodity.name = entries[i++];
    //    tmpCommodity.icon = FindIcon(tmpCommodity.id, entries[i++]);
    //    tmpCommodity.model = FindModel(tmpCommodity.id, entries[i++]);
    //    tmpCommodity.container = FindContainer(tmpCommodity.id, entries[i++]);
    //    tmpCommodity.minPrice = float.Parse(entries[i++]);
    //    tmpCommodity.volume = float.Parse(entries[i++]);
    //    tmpCommodity.mass = float.Parse(entries[i++]);
    //    tmpCommodity.description = entries[i];

    //    return tmpCommodity;
    //}

    //private WeaponC ProcessWeapon (string[] entries)
    //{
    //    WeaponC tmpCommodity = new WeaponC();
    //    int i = 0;

    //    tmpCommodity.id = int.Parse(entries[i++]);
    //    tmpCommodity.name = entries[i++];
    //    tmpCommodity.icon = FindIcon(tmpCommodity.id, entries[i++]);
    //    tmpCommodity.model = FindModel(tmpCommodity.id, entries[i++]);
    //    tmpCommodity.container = FindContainer(tmpCommodity.id, entries[i++]);
    //    tmpCommodity.minPrice = float.Parse(entries[i++]);
    //    tmpCommodity.volume = float.Parse(entries[i++]);
    //    tmpCommodity.mass = float.Parse(entries[i++]);
    //    tmpCommodity.description = entries[i];

    //    return tmpCommodity;
    //}

    private string RemoveTabs (string str)
    {
        return str.Replace("\t", "");
    }

    private void AddItem (ItemC item)
    {
        if(!ContainsItem(item.id))
        {
            items.Add(item.id, item);
        }
        else
        {
            Debug.LogError("The item dictionary already contains an item with the ID '" + item.id + "'");
        }
    }
}
