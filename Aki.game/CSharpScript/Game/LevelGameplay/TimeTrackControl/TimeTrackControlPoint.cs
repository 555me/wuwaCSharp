using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.TimeTrackControl;

public class TimeTrackControlPoint : UiPanelBase
{
	public enum ETimeTrackControlPoint
	{
		Point,
		Panel,
		Normal,
		Disable
	}

	public const string SHOW = "Show";

	public const string HIDE = "Hide";

	private Rotator? Rotator;

	public int Index;

	public LevelSequencePlayer? SequencePlayer;

	public TimeTrackControlPoint(UUIItem uiItem, int index, float angle)
	{
		Index = index;
		Rotator = Rotator.Create(0f, angle, 0f);
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		SequencePlayer = new LevelSequencePlayer(uiItem);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		GetItem(2).SetUIActive(true);
		GetItem(3).SetUIActive(false);
		if (Rotator != null)
		{
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				FRotator val = Rotator.ToUeRotator();
				item.SetUIRelativeRotation(ref val);
			}
		}
		AddEvent();
	}

	public void HandleDisplay(bool inShow)
	{
	}

	protected override void OnBeforeDestroy()
	{
		Rotator = null;
		SequencePlayer?.Clear();
		SequencePlayer = null;
		RemoveEvent();
		Destroy();
	}

	public void AddEvent()
	{
	}

	public void RemoveEvent()
	{
	}

	public void UpdateState(bool inEnable)
	{
		if (inEnable)
		{
			GetItem(2).SetUIActive(true);
			GetItem(3).SetUIActive(false);
		}
		else
		{
			GetItem(2).SetUIActive(false);
			GetItem(3).SetUIActive(true);
		}
	}

	public void ToggleSelected(bool isSelected)
	{
		if (SequencePlayer != null)
		{
			SequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
			if (isSelected)
			{
				SequencePlayer.PlaySequencePurely("Show");
			}
			else
			{
				SequencePlayer.PlaySequencePurely("Hide");
			}
		}
	}
}
