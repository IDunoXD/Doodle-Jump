using UnityEngine;
using TMPro;

public class Scoreboard : MonoBehaviour
{
	[SerializeField] private ScoreManager scoreManager;
	[SerializeField] private TMP_Text text;

	public void UpdateScore()
	{
		text.text = "Scoreboard:\n";
		for (int i = 0; i < scoreManager.scoreDatas.Count; i++)
		{
			text.text = text.text + scoreManager.scoreDatas[i].dateString + " " + scoreManager.scoreDatas[i].scoreString + "\n";
		}
	}
}
