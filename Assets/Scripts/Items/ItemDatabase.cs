using UnityEngine;
using System.Collections.Generic;
using System.IO;

/// <summary>
/// Class that manages items.
/// </summary>
public class ItemDatabase : MonoBehaviour
{
	public static ItemDatabase ID;

	[SerializeField()]
	private int _itemsNumber;
	public int itemsNumber
	{
		get
		{
			return _itemsNumber;
		}
		set
		{
			_itemsNumber = value;
		}
	}

	private Dictionary<int, Item> items;
	private Dictionary<string, Sprite> itemSprites;
	private Dictionary<string, GameObject> itemModels;
	private Dictionary<string, GameObject> containerModels;


	void Awake ()
	{
		if (ID != null)
		{
			Destroy(ID);
		}
		else
		{
			ID = this;
		}
		DontDestroyOnLoad(this);

		Load();
	}

	public Item GetItem (int itemID)
	{
		if (items.ContainsKey(itemID))
		{
			return items[itemID];
		}
		return new Item();
	}

	public Sprite FindSprite (string spriteID)
	{
		if (itemSprites.ContainsKey(spriteID))
		{
			return itemSprites[spriteID];
		}
		Debug.LogWarning(spriteID + " doest not have a sprite.");
		return itemSprites["Unassigned"];
	}

	public GameObject FindContainer (string containerID)
	{
		if (containerModels.ContainsKey(containerID))
		{
			return containerModels[containerID];
		}
		Debug.LogWarning(containerID + " doest not have a container prefab.");
		return containerModels["Unassigned"];
	}

	public GameObject FindModel (string modelID)
	{
		if (itemModels.ContainsKey(modelID))
		{
			return itemModels[modelID];
		}
		Debug.LogWarning(modelID + " doest not have a model prefab.");
		return itemModels["Unassigned"];
	}

	public ItemType FindItemType (int typeID)
	{
		switch (typeID)
		{
			case 1:
				return ItemType.Bio;
			case 2:
				return ItemType.Energy;
			case 3:
				return ItemType.Food;
			case 4:
				return ItemType.Ore;
			case 5:
				return ItemType.Natural;
			case 6:
				return ItemType.Tech;
			default:
				return ItemType.Undefined;
		}
	}
	
	void Load ()
	{
		TextAsset file = (TextAsset) Resources.Load("Text/Items");
		if (file != null)
		{
			StringReader theReader = new StringReader(file.text);
			_itemsNumber = int.Parse(theReader.ReadLine());

			items = new Dictionary<int, Item>(_itemsNumber);
			itemSprites = new Dictionary<string, Sprite>(_itemsNumber);
			itemModels = new Dictionary<string, GameObject>(_itemsNumber);
			containerModels = new Dictionary<string, GameObject>(_itemsNumber);
			
			GameObject[] tmpItemModels = Resources.LoadAll<GameObject>("Prefabs/Items/Models");
			foreach (GameObject itemModel in tmpItemModels)
			{
				itemModels.Add(itemModel.name, itemModel);
			}
			
			GameObject[] tmpContainerModels = Resources.LoadAll<GameObject>("Prefabs/Items/Containers");
			foreach (GameObject containerModel in tmpContainerModels)
			{
				containerModels.Add(containerModel.name, containerModel);
			}
			
			Sprite[] tmpSprites = Resources.LoadAll<Sprite>("Sprites/Items");
			foreach (Sprite sprite in tmpSprites)
			{
				itemSprites.Add(sprite.name, sprite);
			}

			int n = 0;
			do
			{
				string line;
				Item tmpItem = new Item();

				line = theReader.ReadLine();
				string[] entries = line.Split(',');

				if (entries.Length > 0)
				{
					int i = 0;
					tmpItem.id = int.Parse(entries[i++]);
					tmpItem.name = entries[i++];
					tmpItem.sprite = FindSprite(entries[i++]);
					tmpItem.model = FindModel(entries[i++]);
					tmpItem.container = FindContainer(entries[i++]);
					tmpItem.minPrice = float.Parse(entries[i++]);
					tmpItem.maxPrice = float.Parse(entries[i++]);
					tmpItem.volume = float.Parse(entries[i++]);
					tmpItem.mass = float.Parse(entries[i++]);
					int typeID = int.Parse(entries[i++]);
					tmpItem.type = FindItemType(typeID);
					tmpItem.description = entries[i];
					
					items.Add(tmpItem.id, tmpItem);
				}
				else
				{
					Debug.LogError("Items.txt compromised at line " + (n + 1) + ".");
				}
				++n;
			} while (n < _itemsNumber);
			theReader.Close();
		}
		else
		{
			Debug.LogError("One or more text file were not loaded correctly!");
		}
	}
}
