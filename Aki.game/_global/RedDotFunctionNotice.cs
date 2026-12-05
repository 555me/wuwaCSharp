using System;
using CSharpScript.Game.Common.Event;

public class RedDotFunctionNotice : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.BattleViewResonanceButton;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.SdkPostWebViewRedPointRefresh, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.SdkPostWebViewRedPointRefresh, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return KuroSdkController.Instance.GetPostWebViewRedPointState();
	}
}
