using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

public class SurvivorsRogueTipsPanelBase : UiPanelBase
{
	protected LevelSequencePlayer SequencePlayer;

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
		SequencePlayer.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "Close")
			{
				Hide();
			}
		});
	}

	protected override void OnBeforeShow()
	{
		OnAddEventListener();
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	protected override void OnBeforeHide()
	{
		OnRemoveEventListener();
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnOpenView));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
	}

	protected virtual void OnAddEventListener()
	{
	}

	protected virtual void OnRemoveEventListener()
	{
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.SurvivorsRogueExitView)
		{
			SequencePlayer.PauseSequence();
		}
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.SurvivorsRogueExitView)
		{
			SequencePlayer.ResumeSequence();
		}
	}

	public virtual void ShowTips()
	{
		Show();
		SequencePlayer.StopPlayingSequence();
		SequencePlayer.PlayLevelSequenceByName("Start");
	}

	public void HideTips()
	{
		if (IsShowOrShowing)
		{
			SequencePlayer.StopPlayingSequence();
			SequencePlayer.PlayLevelSequenceByName("Close");
		}
	}
}
