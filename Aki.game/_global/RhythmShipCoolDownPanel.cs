using CSharpScript.Game.Ui;
using UnrealEngine;

public class RhythmShipCoolDownPanel : UiPanelBase
{
	private LevelSequencePlayer? SequencePlayer;

	private TTimerAction? Callback;

	private TimerHandle? CallbackHandle;

	protected override void OnBeforeCreate()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(false);
		}
	}

	public void PlayCoolDownSequence(TTimerAction? callback)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
		SequencePlayer?.PlayLevelSequenceByName("Start");
		if (callback != null)
		{
			Callback = callback;
			CallbackHandle = TimerSystem.Instance.Delay(Callback, 3000f, (Stat)null, (string)null, true, 1f);
		}
	}

	public void StopCoolDownSequence()
	{
		SequencePlayer?.StopPlayingSequence();
		if (CallbackHandle != null && TimerSystem.Instance.Has(CallbackHandle))
		{
			TimerSystem.Instance.Remove(CallbackHandle);
			CallbackHandle = null;
		}
		Callback = null;
	}
}
