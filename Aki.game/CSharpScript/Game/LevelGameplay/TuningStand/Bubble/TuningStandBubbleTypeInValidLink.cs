using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.TuningStand.Bubble;

public class TuningStandBubbleTypeInValidLink : TuningStandBubbleTypeBase
{
	protected new ETuningStandBubbleTriggerType BubbleType = (ETuningStandBubbleTriggerType)2;

	private double PrevPlayTime;

	public override bool TryStartBubble(bool canPlay)
	{
		if (PlayFlow == null)
		{
			return false;
		}
		if (Time.Instance.Now - 20.0 < PrevPlayTime)
		{
			return false;
		}
		PrevPlayTime = Time.Instance.Now;
		CurIndex = 0;
		UpdateBubble();
		return true;
	}

	public TuningStandBubbleTypeInValidLink()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}
}
