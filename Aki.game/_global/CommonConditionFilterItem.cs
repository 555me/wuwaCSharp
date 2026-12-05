using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommonConditionFilterItem : UiPanelBase
{
	private class ECommonConditionFilterItem
	{
		public const int Toggle = 0;

		public const int Text = 1;
	}

	protected TCommonConditionFilterItemFunction? ToggleFunction;

	protected QualityInfo QualityInfo;

	public CommonConditionFilterItem(UUIItem uiItem, QualityInfo qualityInfo)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		QualityInfo = qualityInfo;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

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
		span2[num] = (0, new Action<EToggleState>(ToggleClick));
		BtnBindInfo = list2;
	}

	private void ToggleClick(EToggleState state)
	{
		if (ToggleFunction != null)
		{
			ToggleFunction(QualityInfo.Id, QualityInfo.ConsumeFilterText);
		}
	}

	protected override void OnStart()
	{
		GetText(1).ShowTextNew(QualityInfo.ConsumeFilterText);
	}

	public void SetToggleState(bool bSelected, bool bFire = true)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(bSelected ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, bFire, false, false);
	}

	public void SetToggleFunction(TCommonConditionFilterItemFunction toggleFunction)
	{
		ToggleFunction = toggleFunction;
	}

	public QualityInfo GetQualityInfo()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return QualityInfo;
	}
}
