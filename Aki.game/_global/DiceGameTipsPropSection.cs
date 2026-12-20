using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameTipsPropSection : UiPanelBase
{
	private static class EComponents
	{
		public const int PnlTitle = 0;

		public const int TxtSkill = 1;

		public const int TxtSkillInfo = 2;

		public const int TxtTips = 3;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	internal void Refresh(string? titleKey, string description, string info)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !string.IsNullOrEmpty(titleKey);
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(0);
		if (horizontalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag);
			}
		}
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(3), titleKey);
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!string.IsNullOrEmpty(description));
		}
		if (text != null)
		{
			text.SetText(description, true);
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(!string.IsNullOrEmpty(info));
		}
		if (text2 != null)
		{
			text2.SetText(info, true);
		}
	}
}
