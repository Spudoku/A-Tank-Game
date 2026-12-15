using UnityEngine;
using UnityEngine.UIElements;

public class LineOfSightCollider : MonoBehaviour
{
	public GameObject parentObj;
	public DamageableObject parentDO;

	void Awake()
	{
		if (parentObj == null && transform.parent != null)
		{
			parentObj = transform.parent.gameObject;
		}

		if (parentObj != null && parentDO == null && parentObj.TryGetComponent<DamageableObject>(out var DO))
		{
			parentDO = DO;
		}
	}
}
