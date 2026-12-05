using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolEventChoiceItem : GridProxyAbstract<int>
{
	private class EComponents
	{
		public const int TogChoice = 0;

		public const int TxtChoice = 1;

		public const int PnlTips = 2;

		public const int IconLayout = 3;

		public const int IconItem = 4;
	}

	public Action<int, int>? OnClickChoiceBack;

	public Func<bool>? CanSelectFunc;

	private int OptionId;

	private GenericLayout<SolarSchoolEventChoiceAttrIconItem, int>? IconLayout;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnTogChoiceStateChanged));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(3);
		Func<SolarSchoolEventChoiceAttrIconItem> gridProxyCreateFunction = CreateIconItem;
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		IconLayout = new GenericLayout<SolarSchoolEventChoiceAttrIconItem, int>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)OnCanChoiceChange);
	}

	private bool OnCanChoiceChange()
	{
		return CanSelectFunc?.Invoke() ?? true;
	}

	public override void Refresh(int optionId, bool isSelected, int gridIndex)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		OptionId = optionId;
		Nullable eventCheckOpt = SolarSchoolConfig.Instance.GetEventCheckOpt(OptionId);
		if (!eventCheckOpt.HasValue)
		{
			SetToggleState(isSelected);
			return;
		}
		SolarSchoolEventCheckOpt value = eventCheckOpt.Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.DescKey);
		RefreshIconLayout(value.GetFocusAttrArray() ?? Array.Empty<int>());
		SetToggleState(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}

	private void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
	}

	private SolarSchoolEventChoiceAttrIconItem CreateIconItem()
	{
		return new SolarSchoolEventChoiceAttrIconItem();
	}

	private void RefreshIconLayout(int[] focusAttr)
	{
		List<int> list = new List<int>(focusAttr);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(list.Count > 0);
		}
		IconLayout.RefreshByData(list);
	}

	private void OnTogChoiceStateChanged(EToggleState state)
	{
		OnClickChoiceBack?.Invoke(GridIndex, OptionId);
	}
}
