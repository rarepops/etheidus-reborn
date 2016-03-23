using UnityEngine;
using System.Collections.Generic;
using System;

public class Item
{
	public int id;
	public string name;
	public Sprite sprite
	{
		get
		{
			return ItemDatabase.ID.FindSprite(spriteID);
		}
		set
		{
			spriteID = value.name;
		}
	}
	public GameObject container
	{
		get
		{
			return ItemDatabase.ID.FindContainer(containerID);
		}
		set
		{
			containerID = value.name;
		}
	}
	public GameObject model;
	public float minPrice;
	public float maxPrice;
	public float volume;
	public float mass;
	public ItemType type;
	public string description;

	private string spriteID;
	private string containerID;


	public Item ()
	{
		this.id = 0;
		this.name = "";
		this.spriteID = "";
		this.containerID = "";
		this.minPrice = 0;
		this.maxPrice = 0;
		this.volume = 0;
		this.mass = 0;
		this.type = ItemType.Undefined;
		this.description = "";
	}

	public Item (string name, int id, string spriteID, string containerID, float minPrice, float maxPrice, float volume, float mass, ItemType type, string description)
	{
		this.id = id;
		this.name = name;
		this.spriteID = spriteID;
		this.containerID = containerID;
		this.minPrice = minPrice;
		this.maxPrice = maxPrice;
		this.volume = volume;
		this.mass = mass;
		this.type = type;
		this.description = description;
	}

	public Item (Item item)
	{
		this.id = item.id;
		this.name = item.name;
		this.spriteID = item.spriteID;
		this.containerID = item.containerID;
		this.minPrice = item.minPrice;
		this.maxPrice = item.maxPrice;
		this.volume = item.volume;
		this.mass = item.mass;
		this.type = item.type;
		this.description = item.description;
	}
}