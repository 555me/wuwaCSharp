using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class InfluenceAreaSelectView : UiViewBase
{
	private enum EInfluenceAreaSelectView
	{
		CloseButton,
		CountryArea,
		SpecialArea,
		Title,
		Content,
		ConfirmButton,
		InteractionGroup
	}

	private GenericLayoutNew<AreaButtonItem>? CountryLayout;

	private AreaButtonItem? SpecialItem;

	private int CurrentSelectedAreaId;

	public InfluenceAreaSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIGridLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIInteractionGroup));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(CloseClick));
		num++;
		span2[num] = (5, new Action(ConfirmClick));
		BtnBindInfo = list2;
	}

	private void CloseClick()
	{
		CloseMe();
	}

	private void ConfirmClick()
	{
		EventSystem.Instance.Emit(EEventName.RefreshInfluencePanel, CurrentSelectedAreaId);
		CloseMe();
	}

	protected override void OnStart()
	{
		CountryLayout = new GenericLayoutNew<AreaButtonItem>((UUILayoutBase)(object)GetGridLayout(1), InitItem);
		List<Country> countryList = InfluenceConfig.Instance.GetCountryList();
		CountryLayout.RebuildLayoutByDataNew(countryList);
		SpecialItem = new AreaButtonItem(GetItem(2));
		SpecialItem.UpdateItem(9999);
		SpecialItem.SetToggleFunction(ToggleFunction);
		SpecialItem.SetCanExecuteChange(CanExecuteChange);
	}

	private ILayoutItem<AreaButtonItem> InitItem(object country, UUIItem uiItem, int _)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		AreaButtonItem areaButtonItem = new AreaButtonItem(uiItem);
		Country val = (Country)country;
		areaButtonItem.UpdateItem(val.Id);
		areaButtonItem.SetToggleFunction(ToggleFunction);
		areaButtonItem.SetCanExecuteChange(CanExecuteChange);
		LayoutItem<AreaButtonItem> layoutItem = new LayoutItem<AreaButtonItem>();
		val = (Country)country;
		layoutItem.Key = val.Id;
		layoutItem.Value = areaButtonItem;
		return layoutItem;
	}

	private void ToggleFunction(int areaId)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectedAreaId != 0)
		{
			GetAreaButtonItem(CurrentSelectedAreaId).SetToggleState((EToggleState)0, bFire: false);
		}
		CurrentSelectedAreaId = areaId;
		UUIText text = GetText(3);
		UUIText text2 = GetText(4);
		bool flag = InfluenceReputationModel.Instance.IsCountryUnLock(areaId);
		UUIInteractionGroup interactionGroup = GetInteractionGroup(6);
		if (flag)
		{
			Country value = InfluenceConfig.Instance.GetCountryConfig(areaId).Value;
			LguiUtil.Instance.SetLocalTextNew(text, value.Title);
			LguiUtil.Instance.SetLocalTextNew(text2, value.Desc);
			interactionGroup.SetInteractable(true);
		}
		else
		{
			LguiUtil.Instance.SetLocalText(text, "AreaLockTitle");
			LguiUtil.Instance.SetLocalText(text2, "AreaLockContent");
			interactionGroup.SetInteractable(false);
		}
	}

	private bool CanExecuteChange(int areaId)
	{
		return CurrentSelectedAreaId != areaId;
	}

	private AreaButtonItem? GetAreaButtonItem(int areaId)
	{
		AreaButtonItem layoutItemByKey = CountryLayout.GetLayoutItemByKey(areaId);
		if (layoutItemByKey != null)
		{
			return layoutItemByKey;
		}
		return SpecialItem;
	}

	protected override void OnAfterShow()
	{
		int areaId = (int)OpenParam;
		GetAreaButtonItem(areaId).SetToggleState((EToggleState)1, bFire: true);
	}

	protected override void OnBeforeDestroy()
	{
		CountryLayout.ClearChildren();
		CountryLayout = null;
		SpecialItem.Destroy();
		SpecialItem = null;
	}
}
