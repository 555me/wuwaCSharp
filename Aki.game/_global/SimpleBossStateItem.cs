using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SimpleBossStateItem : UiPanelBase
{
	private static class EChildComponentType
	{
		public const int BossLevelText = 0;

		public const int BossNameText = 1;

		public const int RageItem = 2;

		public const int ToughBg = 3;

		public const int RageBar = 4;

		public const int HpShieldBarItem = 5;

		public const int HpBarItem = 6;

		public const int NormalHpBarSprite = 7;

		public const int BarBufferCanvas = 8;

		public const int BarBufferSprite = 9;

		public const int ShieldBarSprite = 10;

		public const int ToughItem = 11;

		public const int MaxHardnessEffect = 12;

		public const int BuffHorizontalItem = 13;

		public const int HpLight = 14;

		public const int HardnessNormal = 15;

		public const int HardnessBreak = 16;

		public const int FallDownItem = 17;

		public const int FallDownBar = 18;

		public const int FallDownBarSign = 19;

		public const int RageReduceLittle = 20;

		public const int HpFlicker = 21;

		public const int RageReduceLargeCanvas = 22;

		public const int RageReduceLarge = 23;

		public const int RageEmpty = 24;

		public const int AnimSmallHit = 25;

		public const int AnimBigHit = 26;

		public const int AnimToughStart = 27;

		public const int AnimToughHit = 28;

		public const int AnimToughFlick = 29;

		public const int AnimToughClose = 30;

		public const int AnimBreak = 31;

		public const int ExtraItem = 32;

		public const int BloodModeIcon = 33;

		public const int WeaknessContainer = 34;

		public const int HpWeaknessNode = 35;

		public const int HpWeaknessSprite1 = 36;

		public const int HpWeaknessEffect = 37;

		public const int AniHpWeaknessFull = 38;

		public const int AniHpWeaknessBreak = 39;
	}

	private UUIText? BossNameText;

	private UUISprite? HpBarSprite;

	private UUISprite? ShieldBarSprite;

	private UUISprite? HpBufferSprite;

	private float ShieldMax;

	private readonly HpBufferStateMachine HpStateMachine = new HpBufferStateMachine();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIItem)),
			(9, typeof(UUISprite)),
			(10, typeof(UUISprite)),
			(11, typeof(UUIItem)),
			(14, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		BossNameText = GetText(1);
		HpBarSprite = GetSprite(7);
		ShieldBarSprite = GetSprite(10);
		HpBufferSprite = GetSprite(9);
		((UUIItem)GetSprite(14)).SetUIActive(false);
	}

	protected override void OnBeforeShow()
	{
		GetItem(11).SetUIActive(false);
		((UUIItem)GetText(0)).SetUIActive(false);
	}

	protected override void OnBeforeHide()
	{
		StopBarLerpAnimation();
	}

	private float GetSafeHpPercent(FKSC_HeadHpContext headInfo)
	{
		float num = (float)headInfo.CurHp / (float)headInfo.MaxHp;
		if (!(num > 1f))
		{
			return num;
		}
		return 1f;
	}

	public void RefreshBossInfo(FKSC_HeadHpContext headInfo)
	{
		ShieldMax = headInfo.Shield;
		float safeHpPercent = GetSafeHpPercent(headInfo);
		HpStateMachine.TargetPercent = safeHpPercent;
		HpStateMachine.CurrentPercent = safeHpPercent;
	}

	public void SetBossName(string bossName)
	{
		BossNameText.ShowTextNew(bossName);
	}

	public void UpdateHeadStateInfo(FKSC_HeadHpContext headInfo)
	{
		float safeHpPercent = GetSafeHpPercent(headInfo);
		HpBarSprite.SetFillAmount(safeHpPercent);
		PlayBarAnimation(safeHpPercent);
		float num = ((ShieldMax == 0f) ? 0f : ((float)headInfo.Shield / ShieldMax));
		SetShieldBarPercent((num > 1f) ? 1f : num);
	}

	private void PlayBarAnimation(float hpPercent)
	{
		if (hpPercent < HpStateMachine.TargetPercent)
		{
			bool flag = HpStateMachine.IsOriginState();
			HpStateMachine.GetHit(hpPercent, HpStateMachine.CurrentPercent);
			if (flag && !HpStateMachine.IsOriginState())
			{
				SetBarBufferPercent(HpStateMachine.CurrentPercent);
			}
			GetItem(8).SetUIActive(true);
		}
	}

	private void StopBarLerpAnimation()
	{
		GetItem(8).SetUIActive(false);
		HpStateMachine.Reset();
	}

	private void SetBarBufferPercent(float percent)
	{
		UUISprite? hpBufferSprite = HpBufferSprite;
		if (hpBufferSprite != null)
		{
			hpBufferSprite.SetFillAmount(percent);
		}
	}

	private void SetShieldBarPercent(float percent)
	{
		if (percent > 0f)
		{
			ShieldBarSprite.SetFillAmount(percent);
			((UUIItem)ShieldBarSprite).SetUIActive(true);
		}
		else
		{
			((UUIItem)ShieldBarSprite).SetUIActive(false);
		}
	}

	public void OnTick(float delta)
	{
		if (!HpStateMachine.IsOriginState())
		{
			float num = HpStateMachine.UpdatePercent(delta);
			if (num < 0f)
			{
				StopBarLerpAnimation();
			}
			else if (num <= 1f)
			{
				SetBarBufferPercent(num);
			}
		}
	}
}
