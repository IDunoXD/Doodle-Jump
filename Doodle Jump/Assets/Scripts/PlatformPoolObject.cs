using UnityEngine;
using UnityEngine.Pool;

public class PlatformPoolObject : MonoBehaviour
{
	[SerializeField] private Collider2D boxCollider;

	public IObjectPool<PlatformPoolObject> objectPool;

	public void ReturnToPool()
	{
		boxCollider.enabled = false;
		objectPool.Release(this);
	}
}
