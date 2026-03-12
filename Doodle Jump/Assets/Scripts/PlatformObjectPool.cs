using UnityEngine;
using UnityEngine.Pool;

public class PlatformObjectPool : MonoBehaviour
{
	public IObjectPool<PlatformPoolObject> platformPool;

	[SerializeField] private PlatformPoolObject platform;
	[SerializeField] private bool collectionCheck = true;
	[SerializeField] private int defaultCapacity = 20;
	[SerializeField] private int maxSize = 100;

	private void Awake()
	{
		platformPool = new ObjectPool<PlatformPoolObject>(CreateProp, OnGetFromPool, OnReleaseFromPool, OnDestroyPoolProp, collectionCheck, defaultCapacity, maxSize);
	}

	private PlatformPoolObject CreateProp()
	{
		PlatformPoolObject propInstance = Instantiate(platform);
		propInstance.objectPool = platformPool;
		return propInstance;
	}

	private void OnGetFromPool(PlatformPoolObject objectPoolProp)
	{
		objectPoolProp.gameObject.SetActive(true);
	}

	private void OnReleaseFromPool(PlatformPoolObject objectPoolProp)
	{
		objectPoolProp.gameObject.SetActive(false);
	}

	private void OnDestroyPoolProp(PlatformPoolObject objectPoolProp)
	{
		Destroy(objectPoolProp.gameObject);
	}
}
