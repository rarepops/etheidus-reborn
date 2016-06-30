using UnityEngine;
using System.Collections;

public class DisableAfterTime : MonoBehaviour
{
	public GameObject go;
	public float time;

	void Start ()
	{
		Invoke("DisableGameObject", time);
	}

	private void DisableGameObject ()
	{
		go.SetActive(false);
	}
}
