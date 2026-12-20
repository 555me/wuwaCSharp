using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views;

public class MechaSyncLevelDetailDescItem : UiPanelBase
{
	private enum EComponents
	{
		PnlSelf,
		TextDesc
	}

	private string DescKey = string.Empty;

	private float Alpha = -1f;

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

	public void SetTextKey(string descKey, float alpha = -1f)
	{
		DescKey = descKey;
		Alpha = alpha;
		RefreshIfShown();
	}

	protected override void OnAfterShow()
	{
		if (Alpha >= 0f)
		{
			UUIItem? rootItem = GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIItemAlpha(Alpha);
			}
		}
		RefreshDescText();
	}

	private void RefreshIfShown()
	{
		if (IsShow)
		{
			RefreshDescText();
		}
	}

	private void RefreshDescText()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), DescKey);
	}
}
