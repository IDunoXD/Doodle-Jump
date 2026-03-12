using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreUI : MonoBehaviour
{
	[SerializeField] private ScoreManager scoreManager;
	[SerializeField] private TMP_Text text;
	[SerializeField] private bool updateText;
	
	public void UpdateValue()
	{
		text.text = "Score: " + (scoreManager.score / 10).ToString("0");
	}

	private void Update()
	{
		if(!updateText)
			return;
		
		UpdateValue();
	}
}

