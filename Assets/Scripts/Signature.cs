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
	

	public Faction faction
    {
        get
        {
            return new Faction(factionIdInit);
        }
    }
    
    public SignatureType st;

    [SerializeField()]
    private bool _isPlayer;

    public bool IsPlayer ()
    {
        return _isPlayer;
    }
}
