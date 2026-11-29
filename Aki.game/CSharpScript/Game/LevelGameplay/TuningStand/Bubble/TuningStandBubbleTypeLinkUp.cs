using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.TuningStand.Bubble;

public class TuningStandBubbleTypeLinkUp : TuningStandBubbleTypeBase
{
	protected new ETuningStandBubbleTriggerType BubbleType = (ETuningStandBubbleTriggerType)3;

	protected bool HasPlayedOnce;

	public override bool TryStartBubble(bool canPlay)
	{
		if (!canPlay)
		{
			HasPlayedOnce = true;
			return false;
		}
		if (PlayFlow == null || HasPlayedOnce)
		{
			return false;
		}
		HasPlayedOnce = true;
		CurIndex = 0;
		UpdateBubble();
		return true;
	}

	public TuningStandBubbleTypeLinkUp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}
}
