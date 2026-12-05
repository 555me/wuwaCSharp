using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SurvivorsRogueExitView : UiViewBase
{
	public SurvivorsRogueExitView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickBtnSettle)),
			(2, new Action(OnClickBtnExit))
		};
	}

	protected override void OnStart()
	{
		ISurvivorsExitViewParams params_ = OpenParam as ISurvivorsExitViewParams;
		RefreshInfo(params_);
	}

	private void RefreshInfo(ISurvivorsExitViewParams params_)
	{
		bool isExternal = params_.IsExternal;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "SurvivorsExitPopup_confirmText", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { params_.Batch, params_.MaxBatch }));
		UUIText text = GetText(3);
		UUIText text2 = GetText(4);
		UUIText text3 = GetText(5);
		if (isExternal)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "SurvivorsExit_ExternalTitle");
			LguiUtil.Instance.SetLocalTextNew(text2, "SurvivorsExit_ExternalTips");
			LguiUtil.Instance.SetLocalTextNew(text3, "SurvivorsExit_ExternalBut2");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, "SurvivorsExit_InternalTitle");
			LguiUtil.Instance.SetLocalTextNew(text2, "SurvivorsExit_InternalTips");
			LguiUtil.Instance.SetLocalTextNew(text3, "SurvivorsExit_InternalBut2");
		}
	}

	private void OnClickBtnSettle()
	{
		ISurvivorsExitViewParams survivorsExitViewParams = OpenParam as ISurvivorsExitViewParams;
		SurvivorsRogueController.Instance.RequestInstSettle(survivorsExitViewParams.IsExternal);
		CloseMe();
	}

	private void OnClickBtnExit()
	{
		if (!(OpenParam as ISurvivorsExitViewParams).IsExternal)
		{
			SurvivorsRogueController.Instance.LeaveRogueInstance();
		}
		else
		{
			SurvivorsRogueController.Instance.RequestEnterInstByLevelInfo();
		}
		CloseMe();
	}
}
