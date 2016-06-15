using UnityEngine;
using System.Collections;

public class LightPulsing : MonoBehaviour
{
	public float rate;
	public float medianIntensity;
	public float intensityRange;
	[Range(0,360)]
	public float offsetAngle;

	private Light pointLight;
	private float angle;


	void Awake ()
	{
		pointLight = GetComponent<Light>();
	}

	void Update ()
	{
		pointLight.intensity = medianIntensity + intensityRange * Mathf.Sin((offsetAngle + angle) * Mathf.PI / 180);
		angle += 360 * rate * Time.deltaTime;
		angle %= 360;
	}
}
