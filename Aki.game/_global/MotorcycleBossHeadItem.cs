using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleBossHeadItem : UiPanelBase
{
	private static class EComponentBossHeadItem
	{
		public const int Attack = 0;

		public const int BossHead = 1;

		public const int HeadBase = 2;

		public const int BossIcon = 3;

		public const int FinishIcon = 4;

		public const int StateAttack = 5;
	}

	protected EBossState BossState;

	protected UUIItem? Attack;

	protected UUITexture? BossHead;

	protected UUISprite? HeadBase;

	protected UUISprite? BossIcon;

	protected UUISprite? FinishIcon;

	protected UUIItem? StateAttack;

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		Attack = GetItem(0);
		BossHead = GetTexture(1);
		HeadBase = GetSprite(2);
		BossIcon = GetSprite(3);
		FinishIcon = GetSprite(4);
		StateAttack = GetItem(5);
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer.Clear();
		SequencePlayer = null;
	}

	public void SetBossIconPath(string path)
	{
		SetTextureByPath(path, BossHead);
	}

	public void SetBossState(EBossState state, bool bForceRefresh = false)
	{
		if (BossState != state || bForceRefresh)
		{
			BossState = state;
			Refresh();
		}
	}

	protected void Refresh()
	{
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer.StopPlayingSequence();
		if (BossState == EBossState.WaitStart)
		{
			SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath("SP_HeadBgNor"), HeadBase, setSize: true);
			UUISprite? finishIcon = FinishIcon;
			if (finishIcon != null)
			{
				((UUIItem)finishIcon).SetUIActive(false);
			}
			UUIItem? stateAttack = StateAttack;
			if (stateAttack != null)
			{
				stateAttack.SetUIActive(true);
			}
			SequencePlayer.PlaySequencePurely("Start");
			UUITexture? bossHead = BossHead;
			if (bossHead != null)
			{
				Nullable val = null;
				((UUIItem)bossHead).SetChangeColor(false, ref val);
			}
		}
		else if (BossState == EBossState.Battle)
		{
			SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath("SP_HeadBgNor"), HeadBase, setSize: true);
			UUISprite? finishIcon2 = FinishIcon;
			if (finishIcon2 != null)
			{
				((UUIItem)finishIcon2).SetUIActive(false);
			}
			UUIItem? stateAttack2 = StateAttack;
			if (stateAttack2 != null)
			{
				stateAttack2.SetUIActive(true);
			}
			SequencePlayer.PlaySequencePurely("Trigger");
			UUITexture? bossHead2 = BossHead;
			if (bossHead2 != null)
			{
				Nullable val = null;
				((UUIItem)bossHead2).SetChangeColor(false, ref val);
			}
		}
		else if (BossState == EBossState.Finish)
		{
			UUISprite? finishIcon3 = FinishIcon;
			if (finishIcon3 != null)
			{
				((UUIItem)finishIcon3).SetUIActive(true);
			}
			UUIItem? stateAttack3 = StateAttack;
			if (stateAttack3 != null)
			{
				stateAttack3.SetUIActive(false);
			}
			SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath("SP_HeadBgSuccess"), HeadBase, setSize: true);
			SequencePlayer.PlaySequencePurely("Defeat");
			FColor value = FColor.FromHex("375454");
			UUITexture? bossHead3 = BossHead;
			if (bossHead3 != null)
			{
				Nullable val = value;
				((UUIItem)bossHead3).SetChangeColor(true, ref val);
			}
		}
	}
}
