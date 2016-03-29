using UnityEngine;
using System.Collections;

public class ButtonClose : MonoBehaviour
{
	public void Close ()
	{
		transform.parent.gameObject.SetActive(false);
	}
}
