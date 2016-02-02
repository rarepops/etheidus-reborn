using UnityEngine;
using System.Collections.Generic;
using System;

public class Item
{
	public string name;
	public string id;
	public GameObject model;
	public Sprite icon;
	public float minPrice;
	public float maxPrice;
	public float volume;
	public CargoClass cargoClass;
	public ItemType type;
	public string description;

	public Item (string name, string id, GameObject model, Sprite icon, float minPrice, float maxPrice, float volume, CargoClass cargoClass, ItemType type,string description)
	{
		this.name = name;
		this.id = id;
		this.model = model;
		this.icon = icon;
		this.minPrice = minPrice;
		this.maxPrice = maxPrice;
		this.volume = volume;
		this.cargoClass = cargoClass;
		this.type = type;
		this.description = description;
	}
}

public enum ItemType
{
	Bio,
	Energy,
	Food,
	Minerals,
	Natural,
	Tech
}

public enum CargoClass
{
	S,
	M,
	L,
	XL,
	ST
}