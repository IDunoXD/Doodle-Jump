using UnityEngine;
using UnityEngine.Events;

public class TriggerEvents : MonoBehaviour
{
	[SerializeField] private LayerMask layersToTeleport;

	public UnityEvent TriggerEnter;
	public UnityEvent TriggerStay;
	public UnityEvent TriggerExit;

	private void OnTriggerEnter2D(Collider2D other)
	{
		if ((layersToTeleport & (1 << other.gameObject.layer)) != 0)
		{
			TriggerEnter?.Invoke();
		}
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if ((layersToTeleport & (1 << other.gameObject.layer)) != 0)
		{
			TriggerStay?.Invoke();
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if ((layersToTeleport & (1 << other.gameObject.layer)) != 0)
		{
			TriggerExit?.Invoke();
		}
	}
}