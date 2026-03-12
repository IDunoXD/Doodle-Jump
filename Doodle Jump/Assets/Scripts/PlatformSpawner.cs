using System.Collections.Generic;
using UnityEngine;

public class PlatformSpawner : IPausable
{
	[SerializeField] private PlatformObjectPool shortPlatformsPool;
	[SerializeField] private PlatformObjectPool longPlatformsPool;
	[SerializeField] private GameObject[] spawnPoints;
	[SerializeField] private GameObject platformsEnd;
	[SerializeField] private List<PlatformPoolObject> platforms = new List<PlatformPoolObject>();

	private int randomPlatformType;
	private int randomSpawnPointIndex;
	private Vector2 spawnOffset;
	private PlatformPoolObject platform;

	private void Start()
	{
		for(int i = 0; i < platforms.Count; i++)
		{
			platforms[i].objectPool = shortPlatformsPool.platformPool;
		}
	}

	public void Spawn()
	{
		if(paused)
			return;

		randomPlatformType = Random.Range(0, 2);
		randomSpawnPointIndex = Random.Range(0, spawnPoints.Length);
		spawnOffset = Random.insideUnitCircle;

		switch(randomPlatformType)
		{
			case 0:
				platform = shortPlatformsPool.platformPool.Get();
				break;

			case 1:
				platform = longPlatformsPool.platformPool.Get();
				break;

			default:
				break;
		}

		platforms.Add(platform);
		platform.transform.position = spawnPoints[randomSpawnPointIndex].transform.position + new Vector3(spawnOffset.x, spawnOffset.y, 0);
		platform.transform.SetParent(transform);
	}

	private void FixedUpdate()
	{
		if(paused)
			return;

		for(int i = 0; i < platforms.Count; i++)
		{
			if(platforms[i].transform.position.y < platformsEnd.transform.position.y)
			{
				platforms[i].ReturnToPool();
				platforms.Remove(platforms[i]);
			}
		}
	}
}
