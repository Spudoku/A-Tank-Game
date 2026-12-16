using UnityEngine;

[System.Serializable]
public class LevelEvent
{
	public virtual void RunEvent()
	{

	}
}

[System.Serializable]
public class DestroyObject : LevelEvent
{
	[SerializeField] protected GameObject target;
	public override void RunEvent()
	{
		// base.RunEvent();
		if (target.TryGetComponent<DamageableObject>(out var DO))
		{
			DO.Despawn();
		}
		else
		{
			Object.Destroy(target);
		}
	}
}
