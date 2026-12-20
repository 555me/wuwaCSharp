using System.Collections.Generic;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Input.BattleInputData;

public abstract class BattleInputData
{
	public EInputDataType Type;

	public EInputBindingType KeyBindingType;

	public BattleInputData(EInputDataType type, EInputBindingType bindType = EInputBindingType.Original)
	{
		Type = type;
		KeyBindingType = bindType;
	}

	public EInputAction? GetAction(string actionName)
	{
		Dictionary<string, EInputAction> dictionary = OnGetActionMap();
		if (dictionary.ContainsKey(actionName))
		{
			return dictionary[actionName];
		}
		return null;
	}

	public bool HasAction(string actionName)
	{
		return OnGetActionMap().ContainsKey(actionName);
	}

	public EInputAxis? GetAxis(string axisName)
	{
		Dictionary<string, EInputAxis> dictionary = OnGetAxisMap();
		if (dictionary.ContainsKey(axisName))
		{
			return dictionary[axisName];
		}
		return null;
	}

	public string[] GetActionNameList()
	{
		Dictionary<string, EInputAction> dictionary = OnGetActionMap();
		string[] array = new string[dictionary.Count];
		int num = 0;
		foreach (string key in dictionary.Keys)
		{
			array[num] = key;
			num++;
		}
		return array;
	}

	public string[] GetAxisNameList()
	{
		Dictionary<string, EInputAxis> dictionary = OnGetAxisMap();
		string[] array = new string[dictionary.Count];
		int num = 0;
		foreach (string key in dictionary.Keys)
		{
			array[num] = key;
			num++;
		}
		return array;
	}

	public string? GetActionNameByInputAction(EInputAction inputAction)
	{
		foreach (KeyValuePair<string, EInputAction> item in OnGetActionMap())
		{
			if (item.Value == inputAction)
			{
				return item.Key;
			}
		}
		return null;
	}

	public string[] GetMoveAxisList()
	{
		Dictionary<string, EInputAxis> dictionary = OnGetAxisMap();
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, EInputAxis> item in dictionary)
		{
			if (item.Value == EInputAxis.MoveForward || item.Value == EInputAxis.MoveRight)
			{
				list.Add(item.Key);
			}
		}
		string[] array = new string[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = list[i];
		}
		return array;
	}

	public string[] GetCameraAxisList()
	{
		Dictionary<string, EInputAxis> dictionary = OnGetAxisMap();
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, EInputAxis> item in dictionary)
		{
			if (item.Value == EInputAxis.LookUp || item.Value == EInputAxis.Turn || item.Value == EInputAxis.Zoom)
			{
				list.Add(item.Key);
			}
		}
		string[] array = new string[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = list[i];
		}
		return array;
	}

	public bool CheckActionInAllowFightActionNameList(string actionName, InputActionHandle inputActionHandle)
	{
		return OnCheckActionInAllowFightActionNameList(actionName, inputActionHandle);
	}

	public bool CheckAxisInAllowFightAxisNameList(string axisName, InputAxisHandle inputAxisHandle)
	{
		return OnCheckAxisInAllowFightAxisNameList(axisName, inputAxisHandle);
	}

	protected abstract Dictionary<string, EInputAction> OnGetActionMap();

	protected abstract Dictionary<string, EInputAxis> OnGetAxisMap();

	protected virtual bool OnCheckActionInAllowFightActionNameList(string actionName, InputActionHandle inputActionHandle)
	{
		return true;
	}

	protected virtual bool OnCheckAxisInAllowFightAxisNameList(string axisName, InputAxisHandle inputAxisHandle)
	{
		return true;
	}
}
