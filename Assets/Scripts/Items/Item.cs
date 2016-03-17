using UnityEngine;
using System.Collections.Generic;
using System;

public class Item
{
	public string name;
	public string id;
	public Sprite icon;
	public float minPrice;
	public float maxPrice;
	public float volume;
	public float mass;
	public CargoClass cargoClass;
	public ItemType type;
	public string description;

	public Item (string name, string id, Sprite icon, float minPrice, float maxPrice, float volume,float mass, CargoClass cargoClass, ItemType type,string description)
	{
		this.name = name;
		this.id = id;
		this.icon = icon;
		this.minPrice = minPrice;
		this.maxPrice = maxPrice;
		this.volume = volume;
		this.mass = mass;
		this.cargoClass = cargoClass;
		this.type = type;
		this.description = description;
	}
}