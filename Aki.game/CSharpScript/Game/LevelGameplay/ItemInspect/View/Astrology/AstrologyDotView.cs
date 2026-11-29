using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect.View.Astrology;

public class AstrologyDotView : UiPanelBase
{
	private class EComponentType
	{
		public const int YellowItem = 0;

		public const int WhiteItem = 1;
	}

	private UiSequencePlayer? SequencePlayer;

	private bool IsActive;

	private int? PointTagId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
		SequencePlayer.BindOnEndSequenceEvent(SequenceEnd);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	private void SequenceEnd(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			SetActive(visibility: false);
		}
	}

	public void SetDotActive(bool isActive, int? pointTagId = null)
	{
		if (isActive != IsActive)
		{
			IsActive = isActive;
			PointTagId = pointTagId;
			SequencePlayer.StopPrevSequence(needEvent: false, toLastFrame: true);
			if (isActive)
			{
				SetActive(visibility: true);
				SequencePlayer.PlaySequencePurely("Start");
				SequencePlayer.PlaySequencePurely("Loop");
			}
			else
			{
				SequencePlayer.PlaySequencePurely("Close");
			}
		}
	}

	public void SetChecked(bool isChecked)
	{
		GetItem(0).SetUIActive(!isChecked);
		GetItem(1).SetUIActive(isChecked);
	}

	public int? GetPointTagId()
	{
		return PointTagId;
	}
}
