using CSharpScript.Game.LevelGamePlay.Common.GameplayAction;

namespace CSharpScript.Game.LevelGamePlay.FindSunSprite.Performance.SunSpiritMove;

public class SunSpiritActionTicker : GameplayActionTicker
{
	private TimerHandle? MoveTimer;

	public override void PushAction(GameplayAction action)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		base.PushAction(action);
		if (ActionList.Count > 0 && MoveTimer == null)
		{
			MoveTimer = TimerSystem.Instance.Forever((TTimerAction)TickAction, 20f, 1f, (Stat)null, (string)null, true);
		}
	}

	public override void TickAction(float delta)
	{
		base.TickAction(delta);
		if (ActionList.Count <= 0)
		{
			TimerHandle? moveTimer = MoveTimer;
			if (moveTimer != null)
			{
				moveTimer.Remove();
			}
			MoveTimer = null;
		}
	}

	public override void Clear()
	{
		base.Clear();
		TimerHandle? moveTimer = MoveTimer;
		if (moveTimer != null)
		{
			moveTimer.Remove();
		}
		MoveTimer = null;
	}
}
