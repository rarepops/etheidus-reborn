using UnityEngine;
using System.Collections;

public class Signature : MonoBehaviour
{
	public int factionNumberInit;
	public Faction faction=new Faction();
	public SignatureType st;
	public string factionName;
	public bool isPlayer;

	void Start ()
	{
		Initialize();
	}

	public void Initialize ()
	{
		faction.mainFaction = factionNumberInit;
		faction.Initialize();
		factionName = faction.GetName();
	}
}
