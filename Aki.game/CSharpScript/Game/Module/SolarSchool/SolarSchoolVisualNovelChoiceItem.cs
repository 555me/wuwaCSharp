using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.VisualNovel;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolVisualNovelChoiceItem : GridProxyAbstract<VisualNovelChoiceOption>
{
	private static class EComponents
	{
		public const int ChoiceToggle = 0;

		public const int UnlockRootItem = 1;

		public const int LockRootItem = 2;

		public const int ContentText = 3;

		public const int LockTipRootItem = 4;

		public const int LockTipTexture = 5;

		public const int LockTipText = 6;

		public const int StateSprite = 7;
	}

	private const string SELECTED_STATE_SPRITE_RESOURCE_ID = "SP_SolarSchoolExamCheck";

	private const string UNSELECTED_STATE_SPRITE_RESOURCE_ID = "SP_SolarSchoolExamGoto";

	public Action<int>? ChoiceSelected;

	public Func<bool>? CanSelect;

	private bool IsLocked;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnChoiceToggleChanged));
		BtnBindInfo = list2;
	}

	public override void Refresh(VisualNovelChoiceOption option, bool isSelected, int gridIndex)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		GridIndex = gridIndex;
		IsLocked = option.State == EVisualNovelChoiceState.Locked;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		extendToggle.SetToggleState((EToggleState)0, false, false, false);
		((UUISelectableComponent)extendToggle).SetSelfInteractive(!IsLocked);
		GetItem(1).SetUIActive(!IsLocked);
		GetItem(2).SetUIActive(IsLocked);
		GetItem(4).SetUIActive(!string.IsNullOrEmpty(option.ConditionText));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), option.TextKey);
		GetText(6).SetText(option.ConditionText, true);
		RefreshStateSprite(option);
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

	private void RefreshStateSprite(VisualNovelChoiceOption option)
	{
		UUISprite sprite = GetSprite(7);
		if (option.State == EVisualNovelChoiceState.Locked)
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		string resourceId = ((option.State == EVisualNovelChoiceState.Selected) ? "SP_SolarSchoolExamCheck" : "SP_SolarSchoolExamGoto");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		if (string.IsNullOrEmpty(resourcePath))
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		else
		{
			TrySetSpriteByPath(resourcePath, sprite, setSize: false);
		}
	}
}
