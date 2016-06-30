using UnityEngine;

public static class PoolingSystemExtensions
{
	/// <summary>
	/// "Destroys" the object through the pooling system.
	/// </summary>
	public static void DestroyPS (this GameObject theObject)
	{
		PoolingSystem.DestroyPS(theObject);
	}

	/// <summary>
	/// Plays the effect through the pooling system.
	/// </summary>
	public static void PlayEffect (this GameObject particleEffect, int particlesAmount)
	{
		PoolingSystem.PlayEffect(particleEffect, particlesAmount);
	}

	/// <summary>
	/// Plays the sound through the pooling system.
	/// </summary>
	public static void PlaySound (this GameObject soundSource)
	{
		PoolingSystem.PlaySound(soundSource);
	}
}