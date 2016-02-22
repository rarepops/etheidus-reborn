using UnityEngine;
using System.Collections;

public class Signature : MonoBehaviour
{
	public int factionNumberInit;
	public Faction faction=new Faction();
	public FactionAI factionAI=new FactionAI();
	public SignatureType st;
	public string factionName;
	public bool isPlayer;

	void Start ()
	{
		if (isPlayer)
		{
			FactionManager.FM.SetStanding(ref faction, factionNumberInit);
		}
		else
		{
			FactionManager.FM.SetStanding(ref factionAI, factionNumberInit);
			factionName = factionAI.GetName();
		}
	}
}
