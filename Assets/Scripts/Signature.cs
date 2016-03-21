using UnityEngine;
using System.Collections;

public class Signature : MonoBehaviour
{
	public int factionIdInit;
	public Faction faction;
	public SignatureType st;
	public string factionName;
	public bool isPlayer;

	void Start ()
	{
		Initialize();
	}

	public void Initialize ()
	{
		faction = new Faction(factionIdInit);
	}
}
