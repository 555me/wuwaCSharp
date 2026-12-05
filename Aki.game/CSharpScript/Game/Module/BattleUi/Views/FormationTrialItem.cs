using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class FormationTrialItem : UiPanelBase
{
	private enum EFormationTrialItem
	{
		NameText,
		IconImg
	}

	private string? NameHandle;

	private string? IconHandle;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		if (!string.IsNullOrEmpty(NameHandle))
		{
			SetNameTextInternal(NameHandle);
		}
		NameHandle = null;
		if (!string.IsNullOrEmpty(IconHandle))
		{
			SetTrialIconInternal(IconHandle);
		}
		IconHandle = null;
	}

	public void SetNameText(string name)
	{
		if (InAsyncLoading())
		{
			NameHandle = name;
		}
		else
		{
			SetNameTextInternal(name);
		}
	}

	public void SetTrialIcon(string resourceId)
	{
		if (InAsyncLoading())
		{
			IconHandle = resourceId;
		}
		else
		{
			SetTrialIconInternal(resourceId);
		}
	}

	private void SetNameTextInternal(string name)
	{
		GetText(0).SetText(name, true);
	}

	private void SetTrialIconInternal(string resourceId)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, GetSprite(1), setSize: false);
	}
}
