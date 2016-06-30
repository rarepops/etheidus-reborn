using UnityEngine;
using System.Collections;

public class Signature : MonoBehaviour
{
	[SerializeField()]
	private int _factionIdInit;
	public int factionIdInit
	{
		get
		{
			return _factionIdInit;
		}
		set
		{
			_factionIdInit = value;
		}
	}

	public Faction faction;

	[EnumFlag()]
	public SignatureType signatureType;

	[SerializeField()]
	private bool _isPlayer;
	public bool isPlayer
	{
		get
		{
			return _isPlayer;
		}
	}

	public Signature (int factionID)
	{
		factionIdInit = factionID;
	}

	void Start ()
	{
		faction = new Faction(factionIdInit);
	}
}
