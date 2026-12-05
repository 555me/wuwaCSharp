using UnrealEngine;

public class QteAnimItem
{
	private UUIItem? Item;

	private LevelSequencePlayer? LevelSequencePlayer;

	private TimerHandle? DelayTimer;

	private string? CurAnimName;

	private const int START_ANIM_TIME = 400;

	private const string ANIM_START = "Start";

	private const string ANIM_LOOP = "Loop";

	private const string ANIM_CLOSE = "Close";

	private const string ANIM_PRESS = "Press";

	public void Init(UUIItem item)
	{
		Item = item;
		LevelSequencePlayer = new LevelSequencePlayer(Item);
	}

	public void StartAnim(float delay = 0f)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		StopDelayTimer();
		if (delay > 20f)
		{
			DelayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				DelayTimer = null;
				StartAnim();
			}), delay, (Stat)null, (string)null, true, 1f);
			return;
		}
		CurAnimName = "Start";
		PlayAnim(CurAnimName);
		DelayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			DelayTimer = null;
			CurAnimName = "Loop";
			PlayAnim(CurAnimName);
		}), 400f, (Stat)null, (string)null, true, 1f);
	}

	public void StopAnim()
	{
		StopDelayTimer();
		if (CurAnimName != null)
		{
			LevelSequencePlayer.StopSequenceByKey(CurAnimName);
		}
		CurAnimName = null;
		PlayAnim("Close");
	}

	public void PressAnim()
	{
		PlayAnim("Press");
	}

	private void PlayAnim(string animName)
	{
		LevelSequencePlayer.PlaySequencePurely(animName);
	}

	private void StopDelayTimer()
	{
		if (DelayTimer != null)
		{
			TimerSystem.Instance.Remove(DelayTimer);
			DelayTimer = null;
		}
	}

	public void Clear()
	{
		StopDelayTimer();
	}
}
