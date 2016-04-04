using UnityEngine;
using System.Collections.Generic;
using System.IO;

/// <summary>
/// Class that manages items.
/// </summary>
public class ItemDatabase : MonoBehaviour
{
    public static ItemDatabase ID;

    private Dictionary<int, Item> items = new Dictionary<int, Item>();
    private Dictionary<string, Sprite> icons = new Dictionary<string, Sprite>();
    private Dictionary<string, GameObject> models = new Dictionary<string, GameObject>();
    private Dictionary<string, GameObject> containers = new Dictionary<string, GameObject>();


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
        LoadIcons();
        LoadModels();
        LoadContainers();
        LoadCommodities();
        LoadWeapons();
    }

    public bool ContainsItem (int itemID)
    {
        if(items.ContainsKey(itemID))
        {
            return true;
        }
        return false;
    }

    public Item FindItem (int itemID)
    {
        if(items.ContainsKey(itemID))
        {
            return items[itemID];
        }
        Debug.LogWarning("The item with the ID '" + itemID + "' does not exist.");
        return null;
    }

    public Sprite FindSprite (int itemID, string iconID)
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

    private void LoadContainers ()
    {
        GameObject[] tmpContainers = Resources.LoadAll<GameObject>("Prefabs/Items/Containers");
        foreach(GameObject container in tmpContainers)
        {
            containers.Add(container.name, container);
        }
    }

    private void LoadModels ()
    {
        GameObject[] tmpModels = Resources.LoadAll<GameObject>("Prefabs/Items/Models");
        foreach(GameObject model in tmpModels)
        {
            models.Add(model.name, model);
        }
    }

    private void LoadCommodities ()
    {
        TextAsset file = (TextAsset) Resources.Load("Text/Items/Commodities");
        if(file != null)
        {
            StringReader theReader = new StringReader(file.text);
            int fields = theReader.ReadLine().Split('|').Length;
            int n = 1;
            do
            {
                string line;
                Commodity tmpCommodity = new Commodity();

                line = theReader.ReadLine();
                string[] entries = line.Split('|');
                if(entries[0] == "EOF")
                {
                    break;
                }

                if(entries.Length == fields)
                {
                    int i = 0;
                    tmpCommodity.id = int.Parse(RemoveTabs(entries[i++]));
                    if(!ContainsItem(tmpCommodity.id))
                    {
                        tmpCommodity.name = RemoveTabs(entries[i++]);
                        tmpCommodity.icon = FindSprite(tmpCommodity.id, RemoveTabs(entries[i++]));
                        tmpCommodity.model = FindModel(tmpCommodity.id, RemoveTabs(entries[i++]));
                        tmpCommodity.container = FindContainer(tmpCommodity.id, RemoveTabs(entries[i++]));
                        tmpCommodity.minPrice = float.Parse(RemoveTabs(entries[i++]));
                        tmpCommodity.volume = float.Parse(RemoveTabs(entries[i++]));
                        tmpCommodity.mass = float.Parse(RemoveTabs(entries[i++]));
                        tmpCommodity.type = ItemType.Commodity;
                        tmpCommodity.description = RemoveTabs(entries[i]);

                        items.Add(tmpCommodity.id, tmpCommodity);
                    }
                    else
                    {
                        Debug.LogError("The item dictionary already contains an item with the ID '" + tmpCommodity.id + "' - LoadCommodity().");
                    }
                }
                else
                {
                    Debug.LogError("Commodities.txt compromised at line " + n + ".");
                }
                n++;
            } while(true);
            theReader.Close();
        }
        else
        {
            Debug.LogError("Commodities.txt was not loaded successfully!");
        }
    }

    private void LoadWeapons ()
    {
        TextAsset file = (TextAsset) Resources.Load("Text/Items/Weapons");
        if(file != null)
        {
            StringReader theReader = new StringReader(file.text);
            int fields = theReader.ReadLine().Split('|').Length;
            int n = 1;
            do
            {
                string line;
                Weapon tmpWeapon = new Weapon();

                line = theReader.ReadLine();
                string[] entries = line.Split('|');
                if(entries[0] == "EOF")
                {
                    break;
                }

                if(entries.Length == fields)
                {
                    int i = 0;
                    tmpWeapon.id = int.Parse(RemoveTabs(entries[i++]));
                    if(!ContainsItem(tmpWeapon.id))
                    {
                        tmpWeapon.name = RemoveTabs(entries[i++]);
                        tmpWeapon.icon = FindSprite(tmpWeapon.id, RemoveTabs(entries[i++]));
                        tmpWeapon.model = FindModel(tmpWeapon.id, RemoveTabs(entries[i++]));
                        tmpWeapon.container = FindContainer(tmpWeapon.id, RemoveTabs(entries[i++]));
                        tmpWeapon.minPrice = float.Parse(RemoveTabs(entries[i++]));
                        tmpWeapon.volume = float.Parse(RemoveTabs(entries[i++]));
                        tmpWeapon.mass = float.Parse(RemoveTabs(entries[i++]));
                        tmpWeapon.type = ItemType.Weapon;
                        tmpWeapon.description = RemoveTabs(entries[i++]);
                        tmpWeapon.test = RemoveTabs(entries[i]);

                        items.Add(tmpWeapon.id, tmpWeapon);
                    }
                    else
                    {
                        Debug.LogError("The item dictionary already contains an item with the ID '" + tmpWeapon.id + "' - LoadWeapons().");
                    }
                }
                else
                {
                    Debug.LogError("Weapons.txt compromised at line " + n + ".");
                }
                n++;
            } while(true);
            theReader.Close();
        }
        else
        {
            Debug.LogError("Weapons.txt was not loaded successfully!");
        }
    }
    
    private string RemoveTabs (string str)
    {
        return str.Replace("\t", "");
    }
}
