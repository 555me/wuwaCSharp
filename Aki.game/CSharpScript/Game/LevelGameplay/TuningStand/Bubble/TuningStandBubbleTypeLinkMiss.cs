using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.TuningStand.Bubble;

public class TuningStandBubbleTypeLinkMiss : TuningStandBubbleTypeBase
{
	protected new ETuningStandBubbleTriggerType BubbleType = (ETuningStandBubbleTriggerType)4;

	public override bool TryStartBubble(bool canPlay)
	{
		if (PlayFlow == null)
		{
			return false;
		}
		CurIndex = 0;
		UpdateBubble();
		return true;
	}

	public TuningStandBubbleTypeLinkMiss()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}
}
