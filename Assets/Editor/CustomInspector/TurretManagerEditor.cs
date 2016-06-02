using UnityEngine;
using System.Collections;
using UnityEditor;

[CustomEditor(typeof(TurretManager))]
[CanEditMultipleObjects()]
public class TurretManagerEditor : Editor
{
	public override void OnInspectorGUI ()
	{
		//TurretManager tm = (TurretManager) target;
		//tm.turret.shotType = (ShotType) EditorGUILayout.EnumPopup("Shot Type", tm.turret.shotType);
		DrawDefaultInspector();
	}
}