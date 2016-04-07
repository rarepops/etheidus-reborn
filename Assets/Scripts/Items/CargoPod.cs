using UnityEngine;

/// <summary>
/// Class that manages item pods.
/// </summary>
public class CargoPod : MonoBehaviour
{
	[SerializeField()]
	private int _quantity;
	public int quantity
	{
		get
		{
			return _quantity;
		}
		set
		{
			_quantity = value;
		}
	}

	public float mass
	{
		get
		{
			return quantity * item.mass;
		}
	}

	private ItemC item;
	private GameObject containerModel;


	void Awake ()
	{
		transform.rotation = Random.rotation;
	}

	void GenerateContainer ()
	{
		containerModel = (GameObject) Instantiate(item.container, transform.position, transform.rotation);
		containerModel.transform.parent = transform;
	}

	public void SetContainer (ItemC item, int quantity)
	{
		this.item = item;
		this.quantity = quantity;

		GenerateContainer();
	}

	public void SetContainer (CargoPod container)
	{
		this.item = container.item;
		this.quantity = container.quantity;

		GenerateContainer();
	}
}
