using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillNumItem : UiPanelBase
{
	private enum ESkillNumItem
	{
		BgSprite,
		NumText
	}

	private int RemainingUseCount = -1;

	public bool TargetActive;

	private readonly Dictionary<string, Action> OperationMap = new Dictionary<string, Action>();

	public BattleSkillNumItem(UUIItem rootUiItem)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CreateByResourceIdAsync("UiItem_BattleSkillNumItem", rootUiItem));
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		foreach (Action value in OperationMap.Values)
		{
			value();
		}
	}

	public void SetComponentActive(bool visibility)
	{
		TargetActive = visibility;
		if (InAsyncLoading())
		{
			OperationMap["SetActive"] = Callback;
		}
		else
		{
			Callback();
		}
		void Callback()
		{
			SetActive(visibility);
		}
	}

	public void SetTotalCount(int count)
	{
	}

	public void SetRemainingCount(int remainingUseCount)
	{
		if (InAsyncLoading())
		{
			OperationMap["SetRemainingCount"] = Callback;
		}
		else
		{
			Callback();
		}
		void Callback()
		{
			if (RemainingUseCount != remainingUseCount)
			{
				GetText(1).SetText(remainingUseCount.ToString(), true);
				RemainingUseCount = remainingUseCount;
			}
		}
	}

	public void RefreshCountType(int totalUseCount)
	{
	}

	public void RefreshTotalCount(int totalLimitUseCount)
	{
	}
}
