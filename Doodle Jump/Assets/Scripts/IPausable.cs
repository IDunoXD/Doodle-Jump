using UnityEngine;

public class IPausable : MonoBehaviour
{
	protected bool paused = false;

	public virtual void Pause()
	{
		paused = true;
	}

	public virtual void Resume()
	{
		paused = false;
	}
}
