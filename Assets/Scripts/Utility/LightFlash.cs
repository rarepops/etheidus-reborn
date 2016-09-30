using UnityEngine;
using System.Collections;

public class LightFlash : MonoBehaviour
{
    /// <summary>
    /// Initial flash delay.
    /// </summary>
    public float delayInitial = 1;

    /// <summary>
    /// The delay between flash cycles.
    /// </summary>
    public float delayBetweenCycles = 1;

    /// <summary>
    /// Duration of a flash. (1 flash = min-max-min).
    /// </summary>
    public float flashDuration = 1;

    /// <summary>
    /// Number of flashes per cycle.
    /// </summary>
    public int flashesPerCycle = 1;

    /// <summary>
    /// Minimum intensity(range) of the flash.
    /// </summary>
    public float minIntensity = 1;

    /// <summary>
    /// Maximum intensity(range) of the flash.
    /// </summary>
    public float maxIntensity = 2;

    private new Light light;
    private float timeElapsed;
    private float angle; // Used to calculate sinus, >180 means the cycle is finished.
    private float angleStep
    {
        get
        {
            return 180f / flashDuration;
        }
    }
    private float flashesElapsed; // Used to keep track of how many flashes per cycle are left

    private void Awake()
    {
        light = GetComponent<Light>();

        if (light != null)
        {
            light.range = minIntensity;
        }
        flashesElapsed = flashesPerCycle;
        timeElapsed = delayBetweenCycles - delayInitial;
    }

    private void FixedUpdate()
    {
        if (light != null)
        {
            timeElapsed += Time.deltaTime;

            if (timeElapsed > delayBetweenCycles)
            {
                angle += angleStep * Time.deltaTime;
                light.range = minIntensity + (maxIntensity - minIntensity) * Mathf.Sin(angle * Mathf.PI / 180);
            }
            if (angle > 180)
            {
                angle = 0;
                --flashesElapsed;
                if (flashesElapsed == 0)
                {
                    flashesElapsed = flashesPerCycle;
                    timeElapsed = 0;
                    light.range = minIntensity;
                }
            }
        }
    }
}
