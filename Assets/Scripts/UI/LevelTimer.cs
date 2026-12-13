using UnityEngine;
using TMPro;
public class LevelTimer : MonoBehaviour
{
	[SerializeField] TMP_Text time_text;

	public void SetTime(float value)
	{
		// Debug.Log($"[LevelTimer.SetTime] recieved value is  {value}");
		if (value < 10f)
		{
			time_text.SetText("{0:0.000}", value);
		}
		else
		{
			time_text.SetText("{0}", Mathf.RoundToInt(value));
		}
	}
}
