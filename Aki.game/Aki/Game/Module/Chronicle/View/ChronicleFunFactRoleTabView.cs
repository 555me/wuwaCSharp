using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleFunFactRoleTabView : UiTabViewBase
{
	private enum EComponents
	{
		RoleScorllView,
		BtnRoleItem
	}

	private LoopScrollView<ChronicleFunFactRoleItem, ChronicleFunFactData>? RoleScroll;

	private readonly List<ChronicleFunFactData> RoleDataList = new List<ChronicleFunFactData>();

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		UUIItem? item = GetItem(1);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		RoleScroll = new LoopScrollView<ChronicleFunFactRoleItem, ChronicleFunFactData>(loopScrollViewComponent, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null), InitRoleItem);
		RefreshRoleList();
	}

	protected override void OnShowUiTabViewFromToggle()
	{
		if (RoleScroll != null)
		{
			RefreshRoleList();
		}
	}

	protected override void OnShowUiTabViewFromView()
	{
		if (RoleScroll != null)
		{
			RefreshRoleList();
		}
	}

	private ChronicleFunFactRoleItem InitRoleItem()
	{
		return new ChronicleFunFactRoleItem
		{
			OnClickRoleCallBack = OnClickRoleItem
		};
	}

	private void RefreshRoleList()
	{
		RoleDataList.Clear();
		int num = ((ExtraParams is int num2) ? num2 : 0);
		int contentId = ((Params is ChronicleFunFactTabData chronicleFunFactTabData) ? chronicleFunFactTabData.Content.Id : 0);
		foreach (ChronicleFunFactData sortedFunFactData in ChronicleModel.Instance.GetSortedFunFactDataList(contentId))
		{
			if (num <= 0 || sortedFunFactData.ZoneId == num)
			{
				RoleDataList.Add(sortedFunFactData);
			}
		}
		RoleScroll?.RefreshByData(RoleDataList, keepContentPosition: true, null, playGridAnim: true);
	}

	private void OnClickRoleItem(ChronicleFunFactData funFactData)
	{
		ChronicleController.Instance.ReportFunFactClick(funFactData, 1);
		UiManager.Instance.OpenView(EUiViewName.ChronicleFunFactPopupView, new ChronicleFunFactPopupViewParams
		{
			FunFactData = funFactData,
			FunFactDataList = NoLinq.ToList<ChronicleFunFactData>((IEnumerable<ChronicleFunFactData>)RoleDataList)
		});
	}
}
