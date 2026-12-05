using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.TuningStand.Bubble;

public class TuningStandBubbleTypeTooLong : TuningStandBubbleTypeBase
{
	protected new ETuningStandBubbleTriggerType BubbleType = (ETuningStandBubbleTriggerType)7;

	protected bool HasPlayedOnce;

	public override bool TryStartBubble(bool canPlay)
	{
		if (PlayFlow == null || HasPlayedOnce)
		{
			return false;
		}
		HasPlayedOnce = true;
		CurIndex = 0;
		ITuningStandBubbleData tuningStandBubbleData = TalkList[0];
		EventSystem.Instance.Emit(EEventName.TuningStandTooLongTime, tuningStandBubbleData.MainRoleTex != null);
		UpdateBubble();
		return true;
	}

	public TuningStandBubbleTypeTooLong()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}
}
