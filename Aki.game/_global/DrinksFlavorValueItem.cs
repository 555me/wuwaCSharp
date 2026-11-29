using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DrinksFlavorValueItem : UiPanelBase
{
	private class EValue
	{
		public const int PanelOffset = 0;

		public const int TexIcon = 1;

		public const int TxtValue = 2;

		public const int PanelActive = 3;

		public const int TxtActive1 = 4;

		public const int TxtActive2 = 5;
	}

	protected bool OldActive;

	protected LevelSequencePlayer? LevelSequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		LevelSequence = new LevelSequencePlayer(RootItem);
	}

	public void RefreshState(bool isActive, string[] value, bool needAlpha)
	{
		RefreshAnim(isActive);
		RefreshTxt(value, needAlpha);
	}

	private void RefreshTxt(string[] value, bool needAlpha)
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(value.Length == 1);
		}
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(value.Length > 1);
		}
		UUIText? text3 = GetText(5);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(value.Length > 1);
		}
		if (value.Length == 1)
		{
			UUIText? text4 = GetText(2);
			if (text4 != null)
			{
				text4.SetText(value[0], true);
			}
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetAlpha(needAlpha ? 0.5f : 1f);
			}
			return;
		}
		UUIText? text5 = GetText(4);
		if (text5 != null)
		{
			text5.SetText(value[0], true);
		}
		UUIText? text6 = GetText(5);
		if (text6 != null)
		{
			text6.SetText(value[1], true);
		}
		UUIItem? rootItem2 = RootItem;
		if (rootItem2 != null)
		{
			rootItem2.SetAlpha(1f);
		}
	}

	private void RefreshAnim(bool isActive)
	{
		if (!((isActive != OldActive) | isActive))
		{
			return;
		}
		OldActive = isActive;
		if (isActive)
		{
			LevelSequencePlayer? levelSequence = LevelSequence;
			if (levelSequence != null && levelSequence.IsPlayingSequence("Close"))
			{
				LevelSequence?.StopCurrentSequence(needEvent: false, toLastFrame: true);
			}
			LevelSequence?.PlayLevelSequenceByName("Start");
		}
		else
		{
			LevelSequencePlayer? levelSequence2 = LevelSequence;
			if (levelSequence2 != null && levelSequence2.IsPlayingSequence("Start"))
			{
				LevelSequence?.StopCurrentSequence(needEvent: false, toLastFrame: true);
			}
			LevelSequence?.PlayLevelSequenceByName("Close");
		}
	}
}
