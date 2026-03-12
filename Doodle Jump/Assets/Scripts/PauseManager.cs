using UnityEngine;

public class PauseManager : MonoBehaviour
{
	[SerializeField] private IPausable[] pausables;

	public void Pause()
	{
		foreach (var pausable in pausables)
		{
			pausable.Pause();
		}
	}

	public void Resume()
	{
		foreach (var pausable in pausables)
		{
			pausable.Resume();
		}
	}
}
