using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RegressBpLevelUpTipsView : UiViewBase
{
	private class ELevelUpTipsComponents
	{
		public const int TxtCurLevel = 0;

		public const int TxtTargetLevel = 1;

		public const int PanelLevelUpDesc = 2;

		public const int TxtOpenTips = 3;
	}

	public RegressBpLevelUpTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected Obj, but got Unknown
		if (!(OpenParam is IRegressBpLevelUpTipsData { PrevLevel: not null } regressBpLevelUpTipsData))
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIText? text = GetText(3);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
		}
		else
		{
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			UUIText? text2 = GetText(3);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			UUIText? text3 = GetText(0);
			if (text3 != null)
			{
				text3.SetText(regressBpLevelUpTipsData.PrevLevel?.ToString() ?? "", true);
			}
			UUIText? text4 = GetText(1);
			if (text4 != null)
			{
				text4.SetText(regressBpLevelUpTipsData.CurLevel?.ToString() ?? "", true);
			}
		}
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			CloseMe();
		}), 2000f, (Stat)null, (string)null, true, 1f);
	}
}
