using System.Collections.Generic;

namespace CSharpScript.Game.InputSetting;

public class InputKeyDisplayData
{
	public string? ActionOrAxisName;

	public List<string> KeyNameList = new List<string>();

	public Dictionary<string, string> KeyNameMap = new Dictionary<string, string>();

	public bool IsCombination;

	public void RefreshInput(string actionOrAxisName, IReadOnlyList<string> keyNameList)
	{
		ActionOrAxisName = actionOrAxisName;
		KeyNameList.Clear();
		KeyNameList.AddRange(keyNameList);
		IsCombination = false;
	}

	public void RefreshCombinationInput(string actionOrAxisName, IReadOnlyDictionary<string, string> keyNameMap)
	{
		ActionOrAxisName = actionOrAxisName;
		KeyNameMap.Clear();
		foreach (KeyValuePair<string, string> item in keyNameMap)
		{
			KeyNameMap.Add(item.Key, item.Value);
		}
		IsCombination = true;
	}

	public string[]? GetDisplayKeyNameList(int index = 0)
	{
		if (KeyNameMap.Count > 0)
		{
			using Dictionary<string, string>.Enumerator enumerator = KeyNameMap.GetEnumerator();
			if (enumerator.MoveNext())
			{
				KeyValuePair<string, string> current = enumerator.Current;
				return new string[2] { current.Key, current.Value };
			}
		}
		if (KeyNameList.Count > 0)
		{
			return new string[1] { KeyNameList[index] };
		}
		return null;
	}

	public string[]? GetDisplayKeyIconPathList(int index = 0)
	{
		string[] displayKeyNameList = GetDisplayKeyNameList(index);
		if (displayKeyNameList == null)
		{
			return null;
		}
		string[] array = new string[displayKeyNameList.Length];
		for (int i = 0; i < displayKeyNameList.Length; i++)
		{
			string key = displayKeyNameList[i];
			array[i] = InputSettings.Instance.GetKey(key)?.GetKeyIconPath() ?? "";
		}
		return array;
	}

	public bool IsValid()
	{
		return !string.IsNullOrEmpty(ActionOrAxisName);
	}

	public void Reset()
	{
		ActionOrAxisName = null;
		KeyNameList.Clear();
		KeyNameMap.Clear();
	}
}
