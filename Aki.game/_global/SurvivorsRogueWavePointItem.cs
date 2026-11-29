using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SurvivorsRogueWavePointItem : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int NormalWaveRoot = 0;

		public const int NormalWaveFightingIcon = 1;

		public const int NormalWaveCompletedIcon = 2;

		public const int SpecialWaveRoot = 3;

		public const int SpecialWaveFightingIcon = 4;

		public const int SpecialWaveCompletedIcon = 5;

		public const int EndlessCompletedIcon = 6;
	}

	private const string RESET_SEQUENCE_NAME = "MoveBack";

	protected UUIItem? NormalWaveRoot;

	protected UUISprite? NormalWaveFightingIcon;

	protected UUISprite? NormalWaveCompletedIcon;

	protected UUIItem? SpecialWaveRoot;

	protected UUISprite? SpecialWaveFightingIcon;

	protected UUISprite? SpecialWaveCompletedIcon;

	protected UUISprite? EndlessCompletedIcon;

	protected LevelSequencePlayer SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite)),
			(5, typeof(UUISprite)),
			(6, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		NormalWaveRoot = GetItem(0);
		NormalWaveFightingIcon = GetSprite(1);
		NormalWaveCompletedIcon = GetSprite(2);
		SpecialWaveRoot = GetItem(3);
		SpecialWaveFightingIcon = GetSprite(4);
		SpecialWaveCompletedIcon = GetSprite(5);
		EndlessCompletedIcon = GetSprite(6);
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	public void SetState(EWaveType waveType)
	{
		NormalWaveRoot.SetUIActive(waveType == EWaveType.Normal);
		SpecialWaveRoot.SetUIActive(waveType == EWaveType.Special);
		((UUIItem)EndlessCompletedIcon).SetUIActive(waveType == EWaveType.Endless);
		Show();
	}

	public void PlayBubbleSequence()
	{
		SequencePlayer.PlayOrReplaySequenceByName("Move");
	}

	public void PlayResetSequence()
	{
		SequencePlayer.PlayOrReplaySequenceByName("MoveBack");
	}
}
