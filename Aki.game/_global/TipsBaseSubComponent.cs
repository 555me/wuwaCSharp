using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TipsBaseSubComponent(UUIItem rootUiItem) : UiPanelBase
{
	protected readonly Dictionary<string, Action> OperationMap = new Dictionary<string, Action>();

	protected override void OnBeforeShowImplement()
	{
		foreach (Action value in OperationMap.Values)
		{
			value();
		}
		OperationMap.Clear();
	}

	protected override void OnBeforeDestroy()
	{
		OperationMap.Clear();
	}

	public virtual void Refresh(ItemTipsData data)
	{
	}

	public void SetVisible(bool isShow)
	{
		Action action = () =>
		{
			SetActive(isShow);
		};
		if (InAsyncLoading())
		{
			OperationMap["SetVisible"] = action;
		}
		else
		{
			action();
		}
	}

	public virtual void SetLockButtonShow(bool isShow)
	{
	}

	public virtual void SetPanelNumVisible(bool isShow)
	{
	}
}
