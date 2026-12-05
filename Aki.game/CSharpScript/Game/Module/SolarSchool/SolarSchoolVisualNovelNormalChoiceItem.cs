using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.VisualNovel;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolVisualNovelNormalChoiceItem : GridProxyAbstract<VisualNovelChoiceOption>
{
	private static class EComponents
	{
		public const int ChoiceToggle = 0;

		public const int ContentText = 1;
	}

	public Action<int>? ChoiceSelected;

	public Func<bool>? CanSelect;

	private bool IsLocked;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnChoiceToggleChanged));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		((UUISelectableComponent)GetExtendToggle(0)).AllowEventBubbleUp = false;
	}

	public override void Refresh(VisualNovelChoiceOption option, bool isSelected, int gridIndex)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		GridIndex = gridIndex;
		IsLocked = option.State == EVisualNovelChoiceState.Locked;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		extendToggle.SetToggleState((EToggleState)0, false, false, false);
		((UUISelectableComponent)extendToggle).SetSelfInteractive(!IsLocked);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), option.TextKey);
	}

	protected override void OnBeforeDestroy()
	{
		ChoiceSelected = null;
		CanSelect = null;
	}

	private void OnChoiceToggleChanged(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if ((int)toggleState != 1)
		{
			return;
		}
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
		if (!IsLocked)
		{
			Func<bool>? canSelect = CanSelect;
			if (canSelect == null || canSelect())
			{
				ChoiceSelected?.Invoke(GridIndex);
			}
		}
	}
}
