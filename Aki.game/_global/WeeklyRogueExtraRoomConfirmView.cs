using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WeeklyRogueExtraRoomConfirmView : UiViewBase
{
	private enum EComponents
	{
		TxtDesc,
		TxtCount,
		PanelTips,
		TxtTips,
		BtnLeft,
		BtnRight
	}

	protected ExtraRoomTipsData Data;

	public WeeklyRogueExtraRoomConfirmView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickLeft)),
			(5, new Action(OnClickRight))
		};
	}

	protected override void OnStart()
	{
		if (OpenParam is ExtraRoomTipsData extraRoomTipsData)
		{
			Data = extraRoomTipsData;
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "WeRogueScorePopupText", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { extraRoomTipsData.CurScore, extraRoomTipsData.MaxScore }));
			ChildPopView?.PopItem.OverrideBackBtnCallBack(OnClickLeft);
		}
	}

	private void OnClickLeft()
	{
		Data.CancelFunc?.Invoke();
		CloseMe();
	}

	private void OnClickRight()
	{
		Data.ConfirmFunc?.Invoke();
		CloseMe();
	}
}
