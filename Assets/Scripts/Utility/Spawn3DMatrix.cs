using UnityEngine;
using System.Collections.Generic;

//[AddComponentMenu("Cells/3D Matrix Spawner")]
public class Spawn3DMatrix : MonoBehaviour
{
	public GameObject theObject;
	[Range(1, 50)]
	public int x = 1;
	[Range(1, 50)]
	public int y = 1;
	[Range(1, 50)]
	public int z = 1;
	[Range(1, 64)]
	public float distance=5;
	public Vector3 offset;

	public bool refresh;
	public bool randomVector;
	[Range(0, 0.5f)]
	public float randomDistance;

	public bool debugView;

	private Vector3 randomV3 = Vector3.zero;
	private GameObject tmp;

	[ExecuteInEditMode()]
	void Start ()
	{
		SpawnCreate();
	}
	
	void Update ()
	{
		if (refresh)
		{
			refresh = false;
			SpawnClear();
			SpawnCreate();
		}
	}

	[ExecuteInEditMode()]
	public void SpawnCreate ()
	{
		int number = 0;
		for (int i = 0; i < x; i++)
		{
			for (int j = 0; j < y; j++)
			{
				for (int k = 0; k < z; k++)
				{
					if (randomVector)
					{
						randomV3 = Random.insideUnitSphere * distance / 2;
					}
					++number;
					Vector3 computeVector = new Vector3(transform.position.x + i * distance - ((x - 1) * distance) / 2f, transform.position.y + j * distance - ((y - 1) * distance) / 2f, transform.position.z + k * distance - ((z - 1) * distance) / 2f);
					computeVector += new Vector3(offset.x * i, offset.y * j, offset.z * k);
					tmp = (GameObject) Instantiate(theObject, computeVector + randomV3, Quaternion.identity);
					tmp.transform.parent = gameObject.transform;
					tmp.name = tmp.name.Replace("(Clone)", "") + " " + number;

					if (Vector3.Distance(computeVector, computeVector + randomV3) > distance / 2f)
					{
						print(Vector3.Distance(computeVector, computeVector + randomV3) + " " + number);
					}
				}
			}
		}
		InvokeRepeating("UpdateChildren", 0, 1);
	}

	public void SpawnClear ()
	{
		List<GameObject> children = new List<GameObject>();
		foreach (Transform child in transform)
			children.Add(child.gameObject);
		children.ForEach(child => Destroy(child));
	}

	void OnDrawGizmosSelected ()
	{
		if (debugView)
		{
			for (int i = 0; i < x; i++)
				for (int j = 0; j < y; j++)
					for (int k = 0; k < z; k++)
					{
						Vector3 computeVector = new Vector3(transform.position.x + i * distance - ((x - 1) * distance) / 2f, transform.position.y + j * distance - ((y - 1) * distance) / 2f, transform.position.z + k * distance - ((z - 1) * distance) / 2f);
						computeVector += new Vector3(offset.x * i, offset.y * j, offset.z * k);
						if (randomVector)
						{
							Gizmos.color = new Color(1f, 0.5f, 0f);
							Gizmos.DrawWireSphere(computeVector, distance * randomDistance);
						}
						else
						{
							Gizmos.color = Color.green;
							Gizmos.DrawSphere(computeVector, 0.5f);
						}
					}
		}
	}

	Vector3 RandomVector (float min, float max)
	{
		return new Vector3(Random.Range(min, max), Random.Range(min, max), Random.Range(min, max));
	}

	void UpdateChildren ()
	{
		gameObject.name = "Spawner: " + theObject.name + " No: " + transform.childCount;
	}
}