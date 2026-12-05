using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public class TouchUiEditViewModel : IStaticVariableResetter
{
	private static ITouchUiEditItem? CurrentSelectedItem;

	private static UUIItem? RootItem;

	private static Dictionary<int, TouchFingerData> TouchFingerDataMap;

	private static List<Action<ITouchUiEditItem>> DelegatesOnSelectedItemChange;

	static TouchUiEditViewModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void SetCurrentSelectedItem(ITouchUiEditItem? item)
	{
		CurrentSelectedItem = item;
		if (item != null)
		{
			NotifySelectedItemChange(item);
		}
	}

	public static ITouchUiEditItem? GetCurrentSelectedItem()
	{
		return CurrentSelectedItem;
	}

	public static void AddTouchFingerData(TouchFingerData touchFingerData)
	{
		EFingerIndex fingerIndex = touchFingerData.GetFingerIndex();
		TouchFingerDataMap[(int)fingerIndex] = touchFingerData;
	}

	public static void RemoveTouchFingerData(TouchFingerData touchFingerData)
	{
		EFingerIndex fingerIndex = touchFingerData.GetFingerIndex();
		TouchFingerDataMap.Remove((int)fingerIndex);
	}

	public static TouchFingerData? GetTouchFingerData(int fingerIndex)
	{
		return TouchFingerDataMap.GetValueOrDefault(fingerIndex);
	}

	public static int GetTouchFingerDataCount()
	{
		return TouchFingerDataMap.Count;
	}

	public static void SetRootItem(UUIItem rootItem)
	{
		RootItem = rootItem;
	}

	public static UUIItem? GetRootItem()
	{
		return RootItem;
	}

	public static void AddDelegateOnSelectedItemChange(Action<ITouchUiEditItem> delegate_)
	{
		DelegatesOnSelectedItemChange.Add(delegate_);
	}

	public static void RemoveDelegateOnSelectedItemChange(Action<ITouchUiEditItem> delegate_)
	{
		int num = DelegatesOnSelectedItemChange.IndexOf(delegate_);
		if (num != -1)
		{
			DelegatesOnSelectedItemChange.RemoveAt(num);
		}
	}

	public static void NotifySelectedItemChange(ITouchUiEditItem item)
	{
		if (CurrentSelectedItem != item)
		{
			return;
		}
		foreach (Action<ITouchUiEditItem> item2 in DelegatesOnSelectedItemChange)
		{
			item2(item);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		CurrentSelectedItem = null;
		RootItem = null;
		TouchFingerDataMap = new Dictionary<int, TouchFingerData>();
		DelegatesOnSelectedItemChange = new List<Action<ITouchUiEditItem>>();
	}

	public static void ResetStaticDefaultValue()
	{
		CurrentSelectedItem = null;
		RootItem = null;
		TouchFingerDataMap = null;
		DelegatesOnSelectedItemChange = null;
	}
}
