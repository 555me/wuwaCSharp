using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhoneMsgTipViewC : UiViewBase
{
	private enum EComponent
	{
		TxtMsgInfo
	}

	private Nullable MsgData;

	private TimerHandle? Timer;

	private const float CLOSE_TIME = 4000f;

	public PhoneMsgTipViewC(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void OnStart()
	{
		MsgData = OpenParam as Nullable;
		if (!MsgData.HasValue)
		{
			Log.Instance.Error((ELogModule)319, (ELogAuthor)44, "[PhoneMsgTipViewC] MsgData is undefined", default(ReadOnlySpan<(string, object)>));
		}
	}

	protected override void OnAfterShowImplement()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		Timer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			Timer = null;
			CloseAndOpenPhoneMsgPanelViewSmall();
		}), 4000f, (Stat)null, (string)null, true, 1f);
	}

	private void CloseAndOpenPhoneMsgPanelViewSmall()
	{
		UiManager.Instance.CloseAndOpenView(EUiViewName.PhoneMsgTipViewC, EUiViewName.PhoneMsgPanelViewSmall, MsgData);
	}

	private void ReleaseTimer()
	{
		if (Timer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(Timer);
			Timer = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (Timer != null)
		{
			Log.Instance.Error((ELogModule)319, (ELogAuthor)44, "[PhoneMsgTipViewC] Timer is not released", default(ReadOnlySpan<(string, object)>));
			ReleaseTimer();
		}
	}
}
