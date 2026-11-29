using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleArrowBossHpItem : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int ItemHp = 0;

		public const int ArtTextMonsterHp = 1;

		public const int ItemShield = 2;

		public const int ArtTextShield = 3;

		public const int ItemTime = 4;

		public const int TextTime = 5;
	}

	private const int SCROLL_DURATION = 500;

	protected UUIArtText? HpArtText;

	protected UUIArtText? ShieldArtText;

	protected UUIText? TimeText;

	private readonly DigitScroll HpDigitScroll = new DigitScroll();

	private readonly DigitScroll ShieldDigitScroll = new DigitScroll();

	private LevelSequencePlayer? HpSequencePlayer;

	private LevelSequencePlayer? ShieldSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIArtText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIArtText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		HpArtText = GetArtText(1);
		ShieldArtText = GetArtText(3);
		TimeText = GetText(5);
		HpSequencePlayer = new LevelSequencePlayer(GetItem(0));
		ShieldSequencePlayer = new LevelSequencePlayer(GetItem(2));
		HpDigitScroll.Init(0f, 0f, 500f);
		ShieldDigitScroll.Init(0f, 0f, 500f);
	}

	public void UpdateHeadStateInfo(FKSC_HeadHpContext headInfo, bool isScroll = true)
	{
		if (isScroll)
		{
			float num = HpDigitScroll.SetTarget(headInfo.CurHp);
			float num2 = ShieldDigitScroll.SetTarget(headInfo.Shield);
			if (num < 0f)
			{
				HpSequencePlayer?.PlayOrReplaySequenceByName("Hit");
			}
			if (num2 < 0f)
			{
				ShieldSequencePlayer?.PlayOrReplaySequenceByName("Hit");
			}
		}
		else
		{
			HpDigitScroll.Reset(headInfo.CurHp);
			ShieldDigitScroll.Reset(headInfo.Shield);
			GetItem(2).SetUIActive(headInfo.Shield > 0);
		}
		UUIArtText? hpArtText = HpArtText;
		if (hpArtText != null)
		{
			hpArtText.SetText(MotorcycleUtil.CompactNumberFormat(HpDigitScroll.Current));
		}
		UUIArtText? shieldArtText = ShieldArtText;
		if (shieldArtText != null)
		{
			shieldArtText.SetText(MotorcycleUtil.CompactNumberFormat(ShieldDigitScroll.Current));
		}
	}

	public void OnTick(float delta)
	{
		MotorcycleArrowSubModel motorcycleArrowSubModel = (MotorcycleArrowSubModel)KuroSimpleCombatController.Instance.CurSubModel;
		float num = (float)motorcycleArrowSubModel.BossFightTime - (float)Time.Instance.WorldTimeSeconds + (float)motorcycleArrowSubModel.BossFightStartTime;
		UUIText? timeText = TimeText;
		if (timeText != null)
		{
			timeText.SetText(MotorcycleUtil.TimeFormat((num < 0f) ? 0f : num), true);
		}
		if (!HpDigitScroll.IsFinished())
		{
			float num2 = HpDigitScroll.Tick(delta);
			UUIArtText? hpArtText = HpArtText;
			if (hpArtText != null)
			{
				hpArtText.SetText(MotorcycleUtil.CompactNumberFormat(num2));
			}
		}
		if (!ShieldDigitScroll.IsFinished())
		{
			float num3 = ShieldDigitScroll.Tick(delta);
			UUIArtText? shieldArtText = ShieldArtText;
			if (shieldArtText != null)
			{
				shieldArtText.SetText(MotorcycleUtil.CompactNumberFormat(num3));
			}
		}
	}
}
