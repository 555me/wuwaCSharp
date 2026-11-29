using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class ActivityMoraleData : ActivityBaseData
{
	protected override bool GetExDataFinishShowState()
	{
		MoraleModel instance = MoraleModel.Instance;
		if (!instance.IsAllScoreBoxRewardReceived())
		{
			return false;
		}
		if (!instance.IsAllAreaFlagRewardReceived())
		{
			return false;
		}
		return true;
	}

	public override bool GetExDataRedPointShowState()
	{
		MoraleModel instance = MoraleModel.Instance;
		if (instance.RedDotScoreBox())
		{
			return true;
		}
		if (instance.RedDotAreaBuff())
		{
			return true;
		}
		return instance.RedDotFlagBox();
	}

	public override ERedDotName? GetExternalButtonRedPointName()
	{
		return ERedDotName.Morale;
	}

	protected override void PhraseEx(ActivityData data)
	{
		MoraleActivityData moraleActivityData = data.MoraleActivityData;
		if (moraleActivityData != null)
		{
			MoraleModel.Instance.InitActivityData(moraleActivityData);
			EventSystem.Instance.Emit(EEventName.RedDotUpdateMoraleScoreBox);
			EventSystem.Instance.Emit(EEventName.RedDotUpdateMoraleFlagBox);
		}
	}

	public ActivityMoraleController GetController()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return (ActivityMoraleController)ActivityManager.GetActivityController(Type);
	}
}
