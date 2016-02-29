using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;


public class FactionManager : MonoBehaviour
{
	public static FactionManager FM;

	public int factionsNumber;
	public List<string> factionNames = new List<string>();
	public List<string> factionDescriptions = new List<string>();
	public List<string> factionAllies = new List<string>();
	public List<string> factionEnemies = new List<string>();
	public float[][] factionStandings;


	void Awake ()
	{
		if (FM != null)
		{
			Destroy(FM);
		}
		else
		{
			FM = this;
		}
		DontDestroyOnLoad(this);

		Load();
	}

	public float GetStanding (Faction fa1, Faction fa2)
	{
		return fa1.standing[fa2.mainFaction];
	}

	public void CopyStanding (ref Faction fa, int factionNumber)
	{
		fa.standing = new float[factionsNumber];
		for (int i = 0; i < factionsNumber; i++)
		{
			fa.standing[i] = factionStandings[factionNumber][i];
		}
	}

	public void CopyStanding (ref float[] standing, int factionNumber)
	{
		standing = new float[factionsNumber];
		for (int i = 0; i < factionsNumber; i++)
		{
			standing[i] = factionStandings[factionNumber][i];
		}
	}

	public FactionStanding FloatToStanding (float standing)
	{
		if (standing < -30)
		{
			return FactionStanding.Hostile;
		}
		if (standing > 30)
		{
			return FactionStanding.Friendly;
		}
		return FactionStanding.Neutral;
	}

	void Load ()
	{
		short n = 0;
		short mode = 0;
		string line1;
		string line2;

		factionNames.Clear();
		factionDescriptions.Clear();

		TextAsset file1 = (TextAsset) Resources.Load("Text/Factions");
		StringReader theReader1 = null;
		TextAsset file2 = (TextAsset) Resources.Load("Text/Factions Matrix");
		StringReader theReader2 = null;
		if (file1 != null && file2 != null)
		{
			theReader1 = new StringReader(file1.text);
			theReader2 = new StringReader(file2.text);
			factionsNumber = int.Parse(theReader1.ReadLine());
			factionStandings = new float[factionsNumber][];
			do
			{
				line1 = theReader1.ReadLine();
				if (mode != 4)
				{
					switch (mode)
					{
						case 0:
							factionNames.Add(line1);
							++mode;
							break;
						case 1:
							factionDescriptions.Add(line1);
							++mode;
							break;
						case 2:
							factionAllies.Add(line1);
							++mode;
							break;
						case 3:
							factionEnemies.Add(line1);
							++mode;
							break;
					}
				}
				else
				{
					mode = 0;
					line2 = theReader2.ReadLine();
					string[] entries = line2.Split(' ');
					if (entries.Length > 0)
					{
						factionStandings[n] = new float[factionsNumber];
						for (int i = 0; i < factionsNumber; i++)
						{
							factionStandings[n][i] = float.Parse(entries[i]);
						}
						++n;
					}
				}
			} while (n < factionsNumber);
			theReader1.Close();
			theReader2.Close();
		}
		else
		{
			Debug.LogError("One or more text file were not loaded correctly!");
		}
	}
}

public enum FactionStanding
{
	Hostile,
	Neutral,
	Friendly
}
