using UnityEngine;
[System.Serializable]
[CreateAssetMenu(fileName = "SpriteCollection", menuName = "Scriptable Objects/SpriteCollection")]
public class SpriteCollection : ScriptableObject
{
	public Sprite[] sprites;
}
