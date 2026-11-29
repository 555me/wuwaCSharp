using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ReportView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EChildComponentType
	{
		public const int CancelBtn = 0;

		public const int ConfirmBtn = 1;

		public const int ReportInputBox = 2;

		public const int ReportContainer = 3;

		public const int ReportRowTemplate = 4;
	}

	private ReportPersonInfo? TargetPlayerInfo;

	private int ReasonId = -1;

	private LoopScrollView<ReportRowView, ReportPlayerInfo>? ReportLayout;

	private IReadOnlyList<ReportPlayerInfo>? ReportInfoList;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUITextInputComponent)),
			(3, typeof(UUILoopScrollViewComponent)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickCancelBtn)),
			(1, new Action(OnClickConfirmBtn))
		};
	}

	protected override void OnStart()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		TargetPlayerInfo = OpenParam as ReportPersonInfo;
		ReportInfoList = ReportConfig.Instance.GetReportConfigList();
		if (ReportInfoList == null)
		{
			ReportInfoList = Array.Empty<ReportPlayerInfo>();
		}
		ReportLayout = new LoopScrollView<ReportRowView, ReportPlayerInfo>(GetLoopScrollViewComponent(3), (AUIBaseActor)((UActorComponent)GetItem(4)).GetOwner(), CreateGrid);
		if (ReportInfoList.Count > 0)
		{
			ReportPlayerInfo val = ReportInfoList[0];
			ReasonId = val.Id;
		}
		ReportLayout.ReloadData(ReportInfoList);
	}

	protected override void OnBeforeDestroy()
	{
		if (ReportLayout != null)
		{
			ReportLayout.ClearGridProxies();
		}
	}

	public ReportRowView CreateGrid()
	{
		ReportRowView reportRowView = new ReportRowView();
		reportRowView.SetToggleFunction(OnToggleClick);
		return reportRowView;
	}

	private void OnClickCancelBtn()
	{
		UiManager.Instance.CloseView(EUiViewName.ReportView);
	}

	private void OnClickConfirmBtn()
	{
		UUITextInputComponent inputText = GetInputText(2);
		if (ReasonId == -1)
		{
			ScrollingTipsController.Instance.ShowTipsById("ReportReasonNotSelect");
		}
		else
		{
			ReportController.ReportPlayerRequest(TargetPlayerInfo, ReasonId, inputText.GetText());
		}
	}

	private void OnToggleClick(int id)
	{
		ReasonId = id;
	}
}
