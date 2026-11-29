using System;
using CSharpScript.Game.Common.Event;

public class IntroductionRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.SdkIntroductionRedPointRefresh, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.SdkIntroductionRedPointRefresh, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return KuroSdkModel.Instance.IntroductionNoticeState;
	}
}
