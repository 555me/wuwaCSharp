using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View;

public class SheriffReportPop(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private static class EDefine
	{
		public const int BackBtn = 0;

		public const int PanelTab = 1;

		public const int TogSkyEyeTab = 2;

		public const int TogSkyEyeTab2 = 3;

		public const int TxtTitle = 4;

		public const int Content = 5;

		public const int TxtProgress = 6;
	}

	private List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	protected SheriffAnomalyInfo? AnomalyInfo;

	protected SheriffCriminalInfo? CriminalInfo;

	protected TabViewComponent<UiDynamicTab>? TabViewComponent;

	protected int CriminalId;

	protected bool BothPage = true;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBackBtn));
		num++;
		span2[num] = (2, new Action<EToggleState>(OnClickTogSkyEyeTab));
		num++;
		span2[num] = (3, new Action<EToggleState>(OnClickTogSkyEyeTab2));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnSequenceEventStart);
		}
		InitData();
		bool uIActive = BothPage && AnomalyInfo.EndingTime != 0;
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(uIActive);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(3);
		if (extendToggle2 != null)
		{
			((ULGUIBehaviour)extendToggle2).RootUIComp.Get().SetUIActive(uIActive);
		}
		TabDataList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.SheriffReportPop);
		TabViewComponent = new TabViewComponent<UiDynamicTab>(GetItem(5));
	}

	protected override void OnBeforeShow()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(3);
		if (extendToggle2 != null)
		{
			((UUISelectableComponent)extendToggle2).SetSelfInteractive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		TabViewComponent?.DestroyTabViewComponent();
		TabViewComponent = null;
	}

	private void InitData()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		ISheriffReportPopViewParam sheriffReportPopViewParam = OpenParam as ISheriffReportPopViewParam;
		CriminalId = sheriffReportPopViewParam.CriminalId;
		BothPage = sheriffReportPopViewParam.BothPage;
		CriminalInfo = SheriffModel.Instance.GetCriminalInfo(CriminalId);
		SheriffCriminal value = SheriffConfig.Instance.GetCriminalConfigById(CriminalId).Value;
		AnomalyInfo = SheriffModel.Instance.GetAnomalyInfo(value.SheriffAnomalyId);
		SheriffAnomaly value2 = SheriffConfig.Instance.GetAnomalyConfigById(value.SheriffAnomalyId).Value;
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.ShowTextNew(value2.Name);
		}
		int anomalyProgressPercent = SheriffModel.Instance.GetAnomalyProgressPercent(value.SheriffAnomalyId);
		string textStringId = ((anomalyProgressPercent == 100) ? "Sheriff_EventProgress_19" : "Sheriff_EventProgress_1");
		LguiUtil.Instance.SetLocalTextNew(GetText(6), textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>($"{anomalyProgressPercent}%"));
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	private void OnClickTogSkyEyeTab(EToggleState state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		SheriffReportPopParam extraParams = new SheriffReportPopParam
		{
			CriminalId = CriminalId,
			CloseCallback = () =>
			{
				OnClickBackBtn();
			}
		};
		TabViewComponent?.ToggleCallBack(TabDataList[0], EUiTabViewName.SheriffReportDetailItem, null, extraParams);
	}

	private void OnClickTogSkyEyeTab2(EToggleState state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		TabViewComponent?.ToggleCallBack(TabDataList[1], EUiTabViewName.SheriffReportRecordItem, null, CriminalId);
	}

	private void OnSequenceEventStart(string sequenceName, string eventName)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (sequenceName != "Start" || eventName != "Start")
		{
			return;
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(true);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(3);
		if (extendToggle2 != null)
		{
			((UUISelectableComponent)extendToggle2).SetSelfInteractive(true);
		}
		if (BothPage)
		{
			if (AnomalyInfo.EndingTime == 0L)
			{
				UUIExtendToggle? extendToggle3 = GetExtendToggle(2);
				if (extendToggle3 != null)
				{
					extendToggle3.SetToggleState((EToggleState)1, true, false, false);
				}
			}
			else
			{
				UUIExtendToggle? extendToggle4 = GetExtendToggle(3);
				if (extendToggle4 != null)
				{
					extendToggle4.SetToggleState((EToggleState)1, true, false, false);
				}
			}
		}
		else
		{
			UUIExtendToggle? extendToggle5 = GetExtendToggle(3);
			if (extendToggle5 != null)
			{
				extendToggle5.SetToggleState((EToggleState)1, true, false, false);
			}
		}
	}
}
