using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews.FilterSetting;

public class FilterSettingPixListItem : AutoAttachItem<FilterSetting>
{
	private const float INDEXQUARTER = 0.25f;

	private const float INDEXTHREEQUARTER = 0.75f;

	private const int MAXHIERARCHYINDEX = 2;

	private const int MINHIERARCHYINDEX = 1;

	public FilterSettingViewModel? ParentViewModel;

	public UCurveFloat? OffsetCurve;

	public UCurveFloat? ScaleCurve;

	public UCurveFloat? AlphaCurve;

	public FilterSettingPixListItem(AActor? uiItem = null)
		: base(uiItem)
	{
	}

	public override void OnSelect()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		ParentViewModel?.OnIndexChanged?.Invoke(GetCurrentShowItemIndex());
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(true);
		}
	}

	protected override void OnUnSelect()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(false);
		}
	}

	protected override void OnMoveItem()
	{
		float currentMovePercentage = GetCurrentMovePercentage();
		RefreshScaleByCurve(currentMovePercentage);
		RefreshAlphaByCurve(currentMovePercentage);
		RefreshHierarchyIndex(currentMovePercentage);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIExtendToggle))
		};
	}

	protected override void OnRefreshItem(FilterSetting data)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		TrySetTextureByPath(data.SpritePath, GetTexture(0));
		EToggleState val = (EToggleState)((LocalStorage.GetGlobal(ELocalStorageGlobalKey.FilterSettingId, 1) == data.Id) ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
	}

	private void RefreshScaleByCurve(float percentage)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (ScaleCurve != null)
		{
			float floatValue = ScaleCurve.GetFloatValue(percentage);
			FVector uIItemScale = new FVector(floatValue, floatValue, floatValue);
			RootItem.SetUIItemScale(uIItemScale);
		}
	}

	private void RefreshAlphaByCurve(float percentage)
	{
		if (AlphaCurve != null)
		{
			float floatValue = AlphaCurve.GetFloatValue(percentage);
			RootItem.SetUIItemAlpha(floatValue);
		}
	}

	private void RefreshHierarchyIndex(float percentage)
	{
		int num = 2;
		if (percentage <= 0.25f)
		{
			num = 1;
		}
		else if (percentage >= 0.75f)
		{
			num = 1;
		}
		if (RootItem.GetHierarchyIndex() != num)
		{
			RootItem.SetHierarchyIndex(num);
		}
	}
}
