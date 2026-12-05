using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

public class RegressPanel : UiPanelBase
{
	private string RemainTimeText = "";

	private GenericLayout<RoleItem, int>? RoleLayout;

	private TimerHandle? RefreshTimer;

	private ActivityBaseData? ActivityData;

	private ActivityNewPlayerSupportActivityV2Controller? V2Controller;

	private ActivityBaseData? V2ActivityData;

	private bool IsV2ActivityValid;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickJumpBtn));
		BtnBindInfo = list2;
	}

	private void InitV2ActivityData()
	{
		V2Controller = ActivityManager.GetActivityController(108) as ActivityNewPlayerSupportActivityV2Controller;
		V2ActivityData = V2Controller?.ActivityData;
		IsV2ActivityValid = PlayerInfoModel.Instance.NewbieGuideV2 && V2ActivityData != null && V2ActivityData.CheckIfInShowTime();
	}

	public bool CanShowV2Activity()
	{
		InitV2ActivityData();
		return IsV2ActivityValid;
	}

	protected override void OnStart()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		RemainTimeText = ConfigMultiTextLang.GetLocalTextNew("RegressPanelRemainTime", (string)null);
		RoleLayout = new GenericLayout<RoleItem, int>((UUILayoutBase)(object)GetHorizontalLayout(1), InitRoleItem);
		bool checkIfInShowTime = ActivityRegressModel.Instance.CheckIfInShowTime;
		InitV2ActivityData();
		List<int> roleListForPanel = GetRoleListForPanel(checkIfInShowTime);
		RoleLayout.RefreshByData(roleListForPanel);
		if (checkIfInShowTime)
		{
			ActivityData = ActivityRegressModel.Instance.ActivityData;
		}
		else if (IsV2ActivityValid)
		{
			ActivityData = V2ActivityData;
		}
		else
		{
			ActivityData = ActivityNewPlayerSupportController.Instance.ActivityData;
		}
		RefreshTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTimerRefresh, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
		OnTimerRefresh(0f);
	}

	private List<int> GetRoleListForPanel(bool inRegress)
	{
		if (inRegress)
		{
			return ActivityRegressModel.Instance.GetGachaPoolUpRole();
		}
		if (IsV2ActivityValid && V2Controller != null)
		{
			return V2Controller.CollectAdventureV2RoleIds();
		}
		return ActivityRegressModel.Instance.GetGachaPoolUpRole();
	}

	private void OnTimerRefresh(float _)
	{
		if (ActivityData != null && ActivityData.CheckIfInShowTime())
		{
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityData.EndShowTime, RemainTimeText);
			GetText(0).SetText(remainTimeText, true);
		}
	}

	private void ClearTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(RefreshTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
	}

	private RoleItem InitRoleItem()
	{
		return new RoleItem();
	}

	private void OnClickJumpBtn()
	{
		if (ActivityRegressModel.Instance.CheckIfInShowTime)
		{
			IActivityRegressMainViewOpenData activityRegressMainViewOpenData = new IActivityRegressMainViewOpenData
			{
				SubView = EActivityMainSubViewNewType.Adventure,
				OpenType = EActivityRegressMainViewOpenDataType.Regress
			};
			UiManager.Instance.OpenView(EUiViewName.ActivityRegressMainView, activityRegressMainViewOpenData);
			return;
		}
		InitV2ActivityData();
		if (IsV2ActivityValid && V2Controller != null)
		{
			V2Controller.OpenAdventureV2View();
			return;
		}
		IActivityRegressMainViewOpenData activityRegressMainViewOpenData2 = new IActivityRegressMainViewOpenData
		{
			SubView = EActivityMainSubViewNewType.Adventure,
			OpenType = EActivityRegressMainViewOpenDataType.NewPlayer
		};
		UiManager.Instance.OpenView(EUiViewName.ActivityRegressMainView, activityRegressMainViewOpenData2);
	}

	protected override void OnBeforeDestroy()
	{
		ClearTimer();
	}
}
