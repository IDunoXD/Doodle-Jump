using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Boot : MonoBehaviour
{
	[SerializeField] private float loadTime = 3;

	private IEnumerator Start()
	{
		while(loadTime > 0)
		{
			loadTime -= Time.deltaTime;
			yield return null;
		}
		SceneManager.LoadScene("Menu");
	}
}
