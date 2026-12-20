using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleChangeZoneView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		BackBtn,
		SprIcon,
		TxtTitle,
		SvMapList,
		TogMapItem,
		BtnMask
	}

	private GenericScrollViewNew<ChronicleChangeZoneBgItem, int>? MapScroll;

	private List<int> ZoneIdList = new List<int>();

	private int CurrentZoneId;

	private Action<ChronicleZoneData>? OnChangeZoneClick;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBackBtn));
		num++;
		span2[num] = (5, new Action(OnClickBackBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		Func<ChronicleChangeZoneBgItem> gridProxyCreateFunction = InitBgItem;
		UUIItem? item = GetItem(4);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		MapScroll = new GenericScrollViewNew<ChronicleChangeZoneBgItem, int>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
		ChronicleChangeZoneViewParams chronicleChangeZoneViewParams = OpenParam as ChronicleChangeZoneViewParams;
		ZoneIdList = chronicleChangeZoneViewParams?.ZoneIdList ?? new List<int>();
		if (chronicleChangeZoneViewParams == null || !chronicleChangeZoneViewParams.ShowLockedZones)
		{
			ZoneIdList = NoLinq.ToList<int>(NoLinq.Where<int>((IEnumerable<int>)ZoneIdList, (Func<int, bool>)ChronicleModel.Instance.IsZoneUnlocked));
		}
		CurrentZoneId = chronicleChangeZoneViewParams?.CurrentZoneId ?? 0;
		OnChangeZoneClick = chronicleChangeZoneViewParams?.OnChangeZoneClick;
		RefreshAllInfo();
	}

	protected override UUIItem OnGetBlurRootItem()
	{
		UiViewBase uiViewBase = (OpenParam as ChronicleChangeZoneViewParams)?.BlurSourceView;
		if (uiViewBase != null && uiViewBase.IsShowOrShowing && !uiViewBase.IsPendingDestroy)
		{
			return uiViewBase.GetBlurRootItem();
		}
		return base.OnGetBlurRootItem();
	}

	private ChronicleChangeZoneBgItem InitBgItem()
	{
		return new ChronicleChangeZoneBgItem
		{
			OnClickToggleCallBack = OnClickBgItem,
			IsToggleSelectOn = (ChronicleZoneData zoneData) => zoneData.ZoneId == CurrentZoneId
		};
	}

	private void RefreshAllInfo()
	{
		MapScroll?.RefreshByData(ZoneIdList, null, playGridAnim: true);
	}

	private void OnClickBgItem(bool state, ChronicleZoneData zoneData)
	{
		if (state && CurrentZoneId != zoneData.ZoneId)
		{
			MapScroll?.GetScrollItemByKey(CurrentZoneId)?.OnDeselected(fireEvent: false);
			CurrentZoneId = zoneData.ZoneId;
			OnChangeZoneClick?.Invoke(zoneData);
		}
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}
}
