using UnityEngine;
using System.Collections;

public class LightPulsing : MonoBehaviour
{
	public float rate;
	public float medianIntensity;
	public float range;

	private Light pointLight;
	private float angle;


	void Awake ()
	{
		pointLight = GetComponent<Light>();
	}

	void Update ()
	{
		pointLight.intensity = medianIntensity + range * Mathf.Sin(angle * Mathf.PI / 180);
		angle += 360 * rate * Time.deltaTime;
		angle %= 360;
	}
}
