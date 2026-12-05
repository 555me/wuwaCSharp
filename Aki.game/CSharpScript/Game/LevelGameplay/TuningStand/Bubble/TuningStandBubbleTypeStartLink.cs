using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.TuningStand.Bubble;

public class TuningStandBubbleTypeStartLink : TuningStandBubbleTypeBase
{
	protected new ETuningStandBubbleTriggerType BubbleType = (ETuningStandBubbleTriggerType)1;

	private bool HasPlayedOnce;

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
		CurIndex = 0;
		UpdateBubble();
		HasPlayedOnce = true;
		return true;
	}

	public TuningStandBubbleTypeStartLink()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}
}
