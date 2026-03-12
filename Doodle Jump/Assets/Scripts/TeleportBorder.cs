using UnityEngine;

public class TeleportBorder : MonoBehaviour
{
	[SerializeField] private LayerMask layersToTeleport;
	[SerializeField] private Vector2 teleportVector;

	private void OnTriggerEnter2D(Collider2D other)
	{
		//Debug.Log(other.gameObject);
		if ((layersToTeleport & (1 << other.gameObject.layer)) != 0)
		{
			//Debug.Log("teleported " + other.gameObject);
			other.transform.position += new Vector3(Screen.width * teleportVector.x, Screen.height * teleportVector.y, 0);
		}
	}
}
