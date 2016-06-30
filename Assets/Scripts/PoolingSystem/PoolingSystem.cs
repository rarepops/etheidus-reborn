using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PoolingSystem : MonoBehaviour
{
	public static PoolingSystem instance;

	public Pool[] pool;

	public List<GameObject>[] pooledObjects;

	public int defaultPoolAmount = 10;

	public bool canGrow = true;


	void Awake ()
	{
		if (instance != null && instance != this)
		{
			Destroy(this);
		}
		else
		{
			instance = this;
			DontDestroyOnLoad(this);
		}

		Initialize();
	}

	private void Initialize ()
	{
		pooledObjects = new List<GameObject>[pool.Length];

		for (int i = 0; i < pool.Length; i++)
		{
			if (pool[i].prefab != null)
			{
				pooledObjects[i] = new List<GameObject>();

				int poolingAmount = pool[i].amount;
				if (poolingAmount <= 0)
				{
					poolingAmount = defaultPoolAmount;
					pool[i].amount = defaultPoolAmount;
				}

				for (int j = 0; j < poolingAmount; j++)
				{
					GameObject tmpObject = (GameObject) Instantiate(pool[i].prefab);
					tmpObject.SetActive(false);
					pooledObjects[i].Add(tmpObject);
					tmpObject.transform.parent = transform;
				}
			}
			else
			{
				Debug.LogError("The prefab in the object " + i + " in the pool is null!");
			}
		}
	}

	public static void DestroyPS (GameObject theObject)
	{
		theObject.SetActive(false);
	}

	public IEnumerator DestroyPS (GameObject theObject, float time)
	{
		yield return new WaitForSeconds(time);
		theObject.SetActive(false);
	}

	public GameObject InstantiatePS (string objectType)
	{
		GameObject tmpObject = GetPooledItem(objectType);
		if (tmpObject != null)
		{
			tmpObject.SetActive(true);
			return tmpObject;
		}
		return null;
	}

	public GameObject InstantiatePS (string objectType, Vector3 objectPosition, Quaternion objectRotation)
	{
		GameObject tmpObject = GetPooledItem(objectType);
		if (tmpObject != null)
		{
			tmpObject.transform.position = objectPosition;
			tmpObject.transform.rotation = objectRotation;
			tmpObject.SetActive(true);
			return tmpObject;
		}
		return null;
	}

	public GameObject InstantiatePS (string objectType, Vector3 objectPosition, Quaternion objectRotation, GameObject parent)
	{
		GameObject tmpObject = GetPooledItem(objectType);
		if (tmpObject != null)
		{
			tmpObject.transform.position = objectPosition;
			tmpObject.transform.rotation = objectRotation;
			tmpObject.transform.parent = parent.transform;
			tmpObject.SetActive(true);
			return tmpObject;
		}
		return null;
	}

	public static void PlayEffect (GameObject particleEffect, int particlesAmount)
	{
		ParticleSystem tmpParticleSystem = particleEffect.GetComponent<ParticleSystem>();
		if (tmpParticleSystem != null)
		{
			tmpParticleSystem.Emit(particlesAmount);
		}
	}

	public static void PlaySound (GameObject soundSource)
	{
		AudioSource tmpAudioSource = soundSource.GetComponent<AudioSource>();
		if (tmpAudioSource != null)
		{
			tmpAudioSource.PlayOneShot(soundSource.GetComponent<AudioSource>().GetComponent<AudioSource>().clip);
		}
	}

	public GameObject GetPooledItem (string objectType)
	{
		for (int i = 0; i < pool.Length; i++)
		{
			if (pool[i].prefab.name == objectType)
			{
				for (int j = 0; j < pooledObjects[i].Count; j++)
				{
					if (!pooledObjects[i][j].activeInHierarchy)
					{
						return pooledObjects[i][j];
					}
				}

				if (canGrow)
				{
					++pool[i].amount;
					GameObject newItem = (GameObject) Instantiate(pool[i].prefab);
					newItem.SetActive(false);
					pooledObjects[i].Add(newItem);
					newItem.transform.parent = transform;
					return newItem;
				}
				break;
			}
		}
		return null;
	}
}
