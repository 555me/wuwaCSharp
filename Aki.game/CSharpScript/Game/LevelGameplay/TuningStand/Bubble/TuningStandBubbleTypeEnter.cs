using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.TuningStand.Bubble;

public class TuningStandBubbleTypeEnter : TuningStandBubbleTypeBase
{
	protected new ETuningStandBubbleTriggerType BubbleType;

	protected bool HasPlayedOnce;

	public override bool TryStartBubble(bool canPlay)
	{
		if (PlayFlow == null || HasPlayedOnce)
		{
			return false;
		}
		HasPlayedOnce = true;
		UpdateBubble();
		return true;
	}
}
