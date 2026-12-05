using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

public class UiTabSequence : UiTabViewBehavior
{
	private LevelSequencePlayer? LevelSequencePlayer;

	private Dictionary<string, HashSet<Action>>? SequenceFinishEvent;

	private UiTabViewBase? TabView;

	public void SetRootItem(UiTabViewBase tabView)
	{
		TabView = tabView;
	}

	public override void Init()
	{
		LevelSequencePlayer = new LevelSequencePlayer(TabView.GetRootItem());
		LevelSequencePlayer.BindSequenceCloseEvent(FinishSequenceEvent);
	}

	public override void Begin()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
	}

	public override void ShowFromToggle()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Sle");
	}

	public override void ShowFromView()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("ShowView");
	}

	public override void Hide()
	{
		LevelSequencePlayer?.StopCurrentSequence();
	}

	public override void Destroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		SequenceFinishEvent?.Clear();
	}

	public void PlaySequence(string sequenceName)
	{
		LevelSequencePlayer?.PlayLevelSequenceByName(sequenceName);
	}

	public void AddSequenceFinishEvent(string sequenceName, Action finishEvent, bool clear = false)
	{
		if (SequenceFinishEvent == null)
		{
			SequenceFinishEvent = new Dictionary<string, HashSet<Action>>();
		}
		if (!SequenceFinishEvent.TryGetValue(sequenceName, out HashSet<Action> value))
		{
			value = new HashSet<Action>();
			SequenceFinishEvent[sequenceName] = value;
		}
		else if (clear)
		{
			value.Clear();
		}
		value.Add(finishEvent);
	}

	public LevelSequencePlayer? GetLevelSequencePlayer()
	{
		return LevelSequencePlayer;
	}

	private void FinishSequenceEvent(string sequenceName)
	{
		Dictionary<string, HashSet<Action>>? sequenceFinishEvent = SequenceFinishEvent;
		if (sequenceFinishEvent == null || !sequenceFinishEvent.TryGetValue(sequenceName, out HashSet<Action> value))
		{
			return;
		}
		foreach (Action item in value)
		{
			item?.Invoke();
		}
	}
}
