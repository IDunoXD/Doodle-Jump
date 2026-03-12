using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;
using Unity.VisualScripting;

public static class SaveSystem
{
	public static SaveData _saveData = new SaveData();

	[System.Serializable]
	public struct SaveData
	{
		public List<ScoreData> scoreDatas;
	}

	public static string SaveFileName()
	{
		string saveFile = Application.persistentDataPath + "/save" + ".save";
		return saveFile;
	}

	public static void Save()
	{
		File.WriteAllText(SaveFileName(), JsonUtility.ToJson(_saveData, true));
	}

	public static void Load()
	{
		if (File.Exists(SaveFileName()))
		{
			string saveContent = File.ReadAllText(SaveFileName());
			_saveData = JsonUtility.FromJson<SaveData>(saveContent);
		}
		else
		{
			SetDefault();
		}
	}

	public static void SetDefault()
	{
		_saveData.scoreDatas = new List<ScoreData>();
	}

	public static void SaveDatas(List<ScoreData> data) { _saveData.scoreDatas = data; }
}
