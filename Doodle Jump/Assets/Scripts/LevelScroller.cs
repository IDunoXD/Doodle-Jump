using UnityEngine;

public class LevelScroller : IPausable
{
	[SerializeField] private PlatformSpawner platformSpawner;
	[SerializeField] private ScoreManager scoreManager;
	[SerializeField] private float platformSpawnScrollDistance = 100;
	[SerializeField] private float scrollSpeed = 10;

	private float scrollDistance = 0;

	public void Scroll()
	{
		if(paused)
			return;

		scrollDistance += scrollSpeed * Time.fixedDeltaTime;
		scoreManager.score += scrollSpeed * Time.fixedDeltaTime;
		if (scrollDistance > platformSpawnScrollDistance)
		{
			platformSpawner.Spawn();
			scrollDistance -= platformSpawnScrollDistance;
		}

		foreach (Transform child in transform)
		{
			child.position = new Vector3(child.position.x, child.position.y - scrollSpeed * Time.fixedDeltaTime, child.position.z);
		}
	}
}
