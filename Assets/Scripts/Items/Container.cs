using UnityEngine;
using System.Collections;

public class Container : MonoBehaviour
{
	public Item item;
	public GameObject model;
	public int quantity;

	void Awake ()
	{
		transform.rotation = Random.rotation;
	}
}
