using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal sealed class DiceGameTipsPathLinkButton : DiceGameEntryGrid<DiceGameTipsPathLinkData>
{
	private static class EComponents
	{
		public const int BtnLink = 0;

		public const int BtnLinkLocked = 1;

		public const int TxtLink = 2;

		public const int TxtLinkLocked = 3;
	}

	private Action? Clicked;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, (Action)(() =>
		{
			Clicked?.Invoke();
		}));
		BtnBindInfo = list2;
	}

	public override void Refresh(DiceGameTipsPathLinkData data, bool isSelected, int gridIndex)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Clicked = data.Clicked;
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(data.Available);
			}
		}
		UUIButtonComponent? button2 = GetButton(1);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(!data.Available);
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.TextKey);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.TextKey);
	}
}
