using System;
using System.Collections.Generic;
using UnrealEngine;

public class RedDotData : IStaticVariableResetter
{
	private int StateCountInternal;

	public static bool StateByGm;

	private readonly HashSet<UUIItem> UiItemSet = new HashSet<UUIItem>();

	public bool State
	{
		get
		{
			if (StateByGm)
			{
				return StateCountInternal > 0;
			}
			return false;
		}
	}

	public int StateCount
	{
		get
		{
			return StateCountInternal;
		}
		set
		{
			StateCountInternal = ((value >= 0) ? value : 0);
		}
	}

	static RedDotData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		StateByGm = true;
	}

	public static void ResetStaticDefaultValue()
	{
		StateByGm = true;
	}

	public HashSet<UUIItem> GetUiItemSet()
	{
		return UiItemSet;
	}

	public void ClearUiItem()
	{
		UiItemSet.Clear();
	}

	public void SetUiItem(UUIItem uiItem)
	{
		UiItemSet.Add(uiItem);
	}

	public void DeleteUiItem(UUIItem uiItem)
	{
		UiItemSet.Remove(uiItem);
	}

	public bool TryChangeState(bool toState)
	{
		if (toState == State)
		{
			return false;
		}
		int num = (toState ? 1 : (-1));
		StateCount += num;
		UpdateRedDotUIActive();
		return true;
	}

	public void UpdateRedDotUIActive()
	{
		SetUIItemActive(State);
	}

	public void SetUIItemActive(bool value)
	{
		foreach (UUIItem item in UiItemSet)
		{
			if (((UnrealObject)item).IsValid())
			{
				item.SetUIActive(value);
			}
		}
	}

	public bool OnChildrenStateChange(bool toState)
	{
		int num = (toState ? 1 : (-1));
		bool state = State;
		StateCount += num;
		if (state == State)
		{
			return false;
		}
		UpdateRedDotUIActive();
		return true;
	}
}
