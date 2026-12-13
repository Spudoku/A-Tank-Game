// using UnityEngine;
// using UnityEditor;
// using NUnit.Framework;
// [CustomEditor(typeof(LevelData))]
// public class LevelDataEditor : Editor
// {
// 	// Serialized Properties
// 	SerializedProperty objective;

// 	[Header("Type 0: Defeat Object")]
// 	public SerializedProperty objToDefeat;

// 	[Header("Type 1: Survive For Time")]
// 	public SerializedProperty survivalTime;               // time to survive in seconds

// 	[Header("Type 2: Protect Object")]
// 	public SerializedProperty protectTime;
// 	public SerializedProperty protectObj;

// 	[Header("Type 3: getToLocation")]
// 	public SerializedProperty locationMarker;
// 	public SerializedProperty radius;                   // how close player needs to be from locationMarker


// 	private string[] fieldsToHide;

// 	void OnEnable()
// 	{
// 		objective = serializedObject.FindProperty("objective");

// 		objToDefeat = serializedObject.FindProperty("objToDefeat");

// 		protectObj = serializedObject.FindProperty("protectObj");


// 		locationMarker = serializedObject.FindProperty("locationMarker");
// 		radius = serializedObject.FindProperty("radius");

// 		fieldsToHide = new string[] { "objToDefeat", "protectObj", "locationMarker", "radius" };
// 	}

// 	public override void OnInspectorGUI()
// 	{
// 		serializedObject.Update();


// 		// 1. Begin tracking changes
// 		EditorGUI.BeginChangeCheck();
// 		DrawPropertiesExcluding(serializedObject, fieldsToHide);
// 		// base.OnInspectorGUI();
// 		EditorGUILayout.Space(); // Add some breathing room
// 		if (EditorGUI.EndChangeCheck())
// 		{
// 			Debug.Log("Detected a change!");
// 		}
// 		EditorGUILayout.LabelField("Objectives List", EditorStyles.boldLabel);

// 		if (objective.arraySize <= 0)
// 		{
// 			EditorGUILayout.HelpBox("ERROR: Add at least one Level Objective", MessageType.Error);
// 		}
// 		else
// 		{
// 			for (int i = 0; i < objective.arraySize; i++)
// 			{
// 				switch (objective.GetArrayElementAtIndex(i).enumValueIndex)
// 				{
// 					case (int)Level.LevelObjective.defeatObject:

// 						GUILayout.Label("Defeat Object:");
// 						EditorGUILayout.PropertyField(objToDefeat, new GUIContent("Poop"));
// 						break;

// 					case (int)Level.LevelObjective.surviveForTime:
// 						GUILayout.Label("Survive for Time Limit:");
// 						// EditorGUILayout.PropertyField(survivalTime, new GUIContent("Poop"));

// 						break;

// 					case (int)Level.LevelObjective.protectObject:
// 						GUILayout.Label("Protect Object:");
// 						// EditorGUILayout.PropertyField(protectTime, new GUIContent("Poop"));
// 						EditorGUILayout.PropertyField(protectObj, new GUIContent("Poop"));
// 						break;

// 					case (int)Level.LevelObjective.getToLocation:
// 						GUILayout.Label("Get To Location:");
// 						// EditorGUILayout.PropertyField(locationMarker, new GUIContent("Poop"));
// 						EditorGUILayout.PropertyField(radius, new GUIContent("Poop"));
// 						break;
// 				}
// 			}
// 		}



// 		// Always save modifications back to the object
// 		serializedObject.ApplyModifiedProperties();
// 	}


// }
