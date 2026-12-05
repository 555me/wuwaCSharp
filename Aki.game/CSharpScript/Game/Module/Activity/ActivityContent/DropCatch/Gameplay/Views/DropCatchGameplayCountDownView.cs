using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

public class DropCatchGameplayCountDownView : UiPanelBase
{
	private UiSequencePlayer? SequencePlayer;

	public Action? CloseCallback;

	private bool IsFinished;

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
		SequencePlayer.BindOnEndSequenceEvent(OnEndSequence);
	}

	protected override void OnAfterShow()
	{
		SequencePlayer?.PlaySequence("Start");
	}

	private void OnEndSequence(string sequenceName)
	{
		IsFinished = true;
		Destroy();
	}

	public void Pause()
	{
		SequencePlayer?.PauseSequence();
	}

	public void Resume()
	{
		SequencePlayer?.ResumeSequence();
	}

	protected override void OnBeforeDestroy()
	{
		if (IsFinished)
		{
			CloseCallback?.Invoke();
		}
		CloseCallback = null;
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}
}
