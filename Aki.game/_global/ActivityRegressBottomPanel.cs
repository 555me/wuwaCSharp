using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRegressBottomPanel : UiPanelBase
{
	private class EComponents
	{
		public const int PnlDoubleTips = 0;

		public const int PnlTxt = 1;

		public const int BtnConfirmB2 = 2;
	}

	private TRegressOnClickCallback? OnClickCallback;

	private ButtonItem? ButtonItemInternal;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		base.OnStart();
		UUIItem item = GetItem(2);
		ButtonItemInternal = new ButtonItem(item);
		ButtonItemInternal.SetFunction(OnConfirmBtnClick);
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		ButtonItemInternal.BindRedDot(ERedDotName.ActivityRecallTaskEntry);
	}

	protected override void OnAfterHide()
	{
		base.OnAfterHide();
		ButtonItemInternal.UnBindRedDot();
	}

	private void OnConfirmBtnClick(int _)
	{
		OnClickCallback?.Invoke();
	}

	public void BindCallback(TRegressOnClickCallback onCallback)
	{
		OnClickCallback = onCallback;
	}

	public void UnBindCallBack()
	{
		OnClickCallback = null;
	}
}
