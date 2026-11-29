using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.TuningStand.Bubble;

public class TuningStandBubbleTypeLinkComplete : TuningStandBubbleTypeBase
{
	protected new ETuningStandBubbleTriggerType BubbleType = (ETuningStandBubbleTriggerType)5;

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

	public TuningStandBubbleTypeLinkComplete()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}
}
