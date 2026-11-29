using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class FormationLevelUpItem : UiPanelBase
{
	private enum EFormationLevelUpItem
	{
		LevelText
	}

	public string? LevelHandle;

	public FormationLevelUpItem(UUIItem rootUiItem)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_FormationLevelUpItem", rootUiItem));
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		if (LevelHandle != null)
		{
			GetText(0).SetText(LevelHandle, true);
		}
		LevelHandle = null;
	}

	public void SetLevelText(string level)
	{
		if (InAsyncLoading())
		{
			LevelHandle = level;
		}
		else
		{
			GetText(0).SetText(level, true);
		}
	}
}
