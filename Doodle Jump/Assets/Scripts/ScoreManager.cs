using System;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{	
	public List<ScoreData> scoreDatas = new List<ScoreData>();
	public float score;

	private ScoreData scoreData;

	private void Start()
	{
		Load();
	}

	public void Save()
	{
		SaveSystem.SaveDatas(scoreDatas);
		SaveSystem.Save();
	}

	public void Load()
	{
		SaveSystem.Load();
		scoreDatas = SaveSystem._saveData.scoreDatas;
	}

	public void RememberScore()
	{
		AddScoreData(DateTime.Now, score);
		Save();
	}

	public void ResetScore()
	{
		scoreDatas = new List<ScoreData>();
		SaveSystem.SetDefault();
		SaveSystem.Save();
	}
	
	private void AddScoreData(DateTime dt, float score)
	{
		scoreData.dt = dt;
		scoreData.score = score;
		scoreData.dateString = dt.ToString("yyyy-MM-dd");
		scoreData.scoreString = "Score: " + (score / 10).ToString("0");
		scoreDatas.Add(scoreData);
	}

	// private void Update()
	// {
	// 	foreach (var scoreData in scoreDatas)
	// 	{
	// 		Debug.Log(scoreData.dateString + " " + scoreData.scoreString);
	// 	}
	// 	Debug.Log(" ");
	// }
}

[System.Serializable]
public struct ScoreData
{
	public DateTime dt;
	public float score;
	public string dateString;
	public string scoreString;
} 
