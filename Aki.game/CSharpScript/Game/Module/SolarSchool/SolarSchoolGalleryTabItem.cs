using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolGalleryTabItem : UiPanelBase
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int RedDodItem = 1;
	}

	private Action<SolarSchoolGalleryType>? CallBack;

	private SolarSchoolGalleryType? TabType;

	private SolarSchoolActivityData? ActivityData;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickItem));
		BtnBindInfo = list2;
	}

	private void OnClickItem(EToggleState toggleState)
	{
		if (TabType.HasValue)
		{
			CallBack?.Invoke(TabType.Value);
		}
	}

	public SolarSchoolGalleryTabItem(SolarSchoolGalleryType tabType)
	{
		TabType = tabType;
	}

	public void SetClickCallback(Action<SolarSchoolGalleryType> callback)
	{
		CallBack = callback;
	}

	protected override void OnStart()
	{
		ActivityData = SolarSchoolModel.Instance.GetCurrentActivityData();
		if (TabType.HasValue)
		{
			RefreshRedDot();
		}
	}

	public void RefreshRedDot()
	{
		GetItem(1).SetUIActive(HasRedDot());
	}

	private bool HasRedDot()
	{
		if (!TabType.HasValue)
		{
			return false;
		}
		if (TabType.Value != SolarSchoolGalleryType.Ending)
		{
			return ActivityData.HasUnackedGalleryItem(TabType.Value);
		}
		return ActivityData.GetGalleryHasReward(SolarSchoolGalleryType.Ending);
	}

	public void SetSelect(bool isSelected)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isSelected ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}
}
