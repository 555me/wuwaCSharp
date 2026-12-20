using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common.Consume;

public class CommonConditionFilterComponent : UiNavigationView
{
	private class ECommonConditionFilterComponent
	{
		public const int MaskButton = 0;

		public const int ConditionViewItem = 1;

		public const int Layout = 2;
	}

	protected GenericLayoutNew<CommonConditionFilterItem>? Layout;

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected TCommonConditionFilterFunction ConditionFunction;

	public CommonConditionFilterComponent(UUIItem uiItem, TCommonConditionFilterFunction conditionFunction)
	{
		ConditionFunction = conditionFunction;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(MaskClick));
		BtnBindInfo = list2;
	}

	private void MaskClick()
	{
		UiLayer.Instance.SetShowMaskLayer("CommonConditionFilterComponent", show: true);
		LevelSequencePlayer.PlayLevelSequenceByName("hide");
	}

	protected override void OnStart()
	{
		Layout = new GenericLayoutNew<CommonConditionFilterItem>((UUILayoutBase)(object)GetVerticalLayout(2), InitItem);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(SequenceFinishEvent);
	}

	public void RefreshQualityList(IReadOnlyList<QualityInfo> data)
	{
		Layout.RebuildLayoutByDataNew((IList)data);
		Layout.GetLayoutItemByKey(0).SetToggleState(bSelected: true);
	}

	private void SequenceFinishEvent(string sequenceName)
	{
		if (sequenceName == "hide")
		{
			SetActive(visibility: false);
			UiLayer.Instance.SetShowMaskLayer("CommonConditionFilterComponent", show: false);
		}
	}

	private ILayoutItem<CommonConditionFilterItem> InitItem(object qualityInfo, UUIItem uiItem, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		CommonConditionFilterItem commonConditionFilterItem = new CommonConditionFilterItem(uiItem, (QualityInfo)qualityInfo);
		commonConditionFilterItem.SetToggleFunction(ToggleFunction);
		return new LayoutItem<CommonConditionFilterItem>
		{
			Key = index,
			Value = commonConditionFilterItem
		};
	}

	private void ToggleFunction(int qualityId, string text)
	{
		ResetComponent();
		SetActive(visibility: false);
		if (ConditionFunction != null)
		{
			ConditionFunction(qualityId, text);
		}
	}

	protected void ResetComponent()
	{
		foreach (CommonConditionFilterItem value in Layout.GetLayoutItemMap().Values)
		{
			value.SetToggleState(bSelected: false, bFire: false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (Layout != null)
		{
			Layout.ClearChildren();
			Layout = null;
		}
	}

	public void UpdateComponent(int qualityId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		SetActive(visibility: true);
		foreach (CommonConditionFilterItem value in Layout.GetLayoutItemMap().Values)
		{
			QualityInfo qualityInfo = value.GetQualityInfo();
			if (qualityInfo.Id == qualityId)
			{
				value.SetToggleState(bSelected: true, bFire: false);
			}
		}
		LevelSequencePlayer.PlayLevelSequenceByName("show");
	}
}
