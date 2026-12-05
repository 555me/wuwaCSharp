using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.FirstPersonTurret.View;

public class FirstPersonTurretRoleHpItem : UiPanelBase
{
	private const float LOW_HP_PERCENT = 0.2f;

	private UUISprite HpBarSprite;

	private UUISprite LowHpBarSprite;

	private UUISprite HpBufferSprite;

	private UUISprite ShieldBarSprite;

	private UUIText HpText;

	private UUIText HpText2;

	private ULGUICanvas HpTextMask;

	private float HpTextWidth;

	private FMargin UeMargin;

	private float CurrentBarPercent = -1f;

	private float TargetBarPercent;

	private float SourceBarPercent;

	private float HpBufferAnimTime = -1f;

	private float HpBufferAnimDuration;

	private float CurHp;

	private float CurHpMax = 1f;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUINiagara));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		HpBarSprite = GetSprite(0);
		LowHpBarSprite = GetSprite(3);
		HpBufferSprite = GetSprite(4);
		ShieldBarSprite = GetSprite(5);
		HpText = GetText(1);
		HpText2 = GetText(7);
		UActorComponent componentByClass = ((UActorComponent)GetItem(8)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUICanvas.StaticClass()));
		HpTextMask = (ULGUICanvas)(object)((componentByClass is ULGUICanvas) ? componentByClass : null);
		HpTextWidth = ((UUIItem)HpText).GetWidth();
		HpBufferAnimDuration = ConfigCommonParamById.GetIntConfig("PlayerHPAttenuateBufferSpeed").GetValueOrDefault();
		UUINiagara? uiNiagara = GetUiNiagara(6);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(10);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		InitHpBar();
	}

	public void Refresh(float hp, float hpMax)
	{
		RefreshHpAndShield(hp, hpMax);
	}

	public void Tick(float delta)
	{
		LerpBarPercent(delta);
	}

	private void InitHpBar()
	{
		((UUIItem)LowHpBarSprite).SetUIActive(false);
		((UUIItem)HpBarSprite).SetUIActive(true);
		((UUIItem)HpBufferSprite).SetUIActive(false);
		((UUIItem)ShieldBarSprite).SetUIActive(false);
	}

	private void RefreshHpAndShield(float hp, float hpMax)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (!(hpMax <= 0f))
		{
			CurHp = hp;
			CurHpMax = hpMax;
			float num = hp / hpMax;
			UeMargin.Right = (0f - (1f - num)) * HpTextWidth;
			HpTextMask.SetRectClipOffset(UeMargin);
			string text = $"{(int)Math.Ceiling(hp)}/{(int)Math.Ceiling(hpMax)}";
			HpText.SetText(text, true);
			HpText2.SetText(text, true);
			SetHpBarPercent(num);
			PlayBarAnimation();
			CurrentBarPercent = num;
		}
	}

	private void SetHpBarPercent(float percent)
	{
		if (percent <= 0.2f)
		{
			((UUIItem)LowHpBarSprite).SetUIActive(true);
			((UUIItem)HpBarSprite).SetUIActive(false);
			LowHpBarSprite.SetFillAmount(percent);
		}
		else
		{
			((UUIItem)LowHpBarSprite).SetUIActive(false);
			((UUIItem)HpBarSprite).SetUIActive(true);
			HpBarSprite.SetFillAmount(percent);
		}
	}

	private void PlayBarAnimation()
	{
		float num = CurHp / CurHpMax;
		float currentBarPercent = CurrentBarPercent;
		if (!(num >= currentBarPercent))
		{
			TargetBarPercent = num;
			SourceBarPercent = currentBarPercent;
			HpBufferAnimTime = 0f;
		}
	}

	private void StopBarLerpAnimation()
	{
		TargetBarPercent = 0f;
		SourceBarPercent = 0f;
		HpBufferAnimTime = -1f;
		((UUIItem)HpBufferSprite).SetUIActive(false);
	}

	private void LerpBarPercent(float delta)
	{
		if (HpBufferAnimTime != -1f)
		{
			if (HpBufferAnimTime >= HpBufferAnimDuration)
			{
				StopBarLerpAnimation();
			}
			else if (!(TargetBarPercent >= SourceBarPercent))
			{
				float num = HpBufferAnimTime / HpBufferAnimDuration;
				float fillAmount = MathUtils.Instance.Lerp(SourceBarPercent, TargetBarPercent, num);
				HpBufferSprite.SetFillAmount(fillAmount);
				((UUIItem)HpBufferSprite).SetUIActive(true);
				HpBufferAnimTime += delta;
			}
		}
	}
}
