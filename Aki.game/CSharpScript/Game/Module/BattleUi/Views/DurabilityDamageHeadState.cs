using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class DurabilityDamageHeadState : HeadStateViewBase
{
	private enum EChildComponentType
	{
		BarBg,
		BarBuffer,
		BufferLight,
		BarProgress,
		BarFull,
		HitEffect,
		DisappearEffect
	}

	private float BarFullWidth;

	private bool IsWaitingOverHit;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUINiagara));
		num2++;
		span[num2] = (6, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_BarSandBag";
	}

	protected override void ActiveBattleHeadState(HeadStateData headStateData)
	{
		base.ActiveBattleHeadState(headStateData);
		((UUIItem)GetSprite(0)).SetUIActive(true);
		((UUIItem)GetSprite(1)).SetUIActive(false);
		((UUIItem)GetSprite(3)).SetUIActive(false);
		((UUIItem)GetSprite(4)).SetUIActive(false);
		GetUiNiagara(5).SetNiagaraUIActive(false, true);
		GetUiNiagara(6).SetNiagaraUIActive(false, true);
		IsWaitingOverHit = false;
		BarFullWidth = ((UUIItem)GetSprite(2)).GetParentAsUIItem().GetWidth();
		if (headStateData.OriginalHp.HasValue)
		{
			CurrentBarPercent = headStateData.OriginalHp.Value / GetMaxHp();
			SetBarDirectly(CurrentBarPercent);
		}
		else
		{
			SetBarDirectly(1f);
		}
		RefreshDurability(GetHpPercent(), bPlayBarAnimation: true);
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void BindCallback()
	{
		base.BindCallback();
		HeadStateData.BindOnSceneItemDurabilityChange(OnSceneItemDurabilityChange);
		HeadStateData.BindOnSceneItemEntityHit(OnSceneItemEntityHit);
	}

	private void OnSceneItemDurabilityChange(int durability)
	{
		RefreshDurability(GetHpPercent(), bPlayBarAnimation: true);
	}

	private void OnSceneItemEntityHit()
	{
		UUINiagara uiNiagara = GetUiNiagara(5);
		if (IsWaitingOverHit && uiNiagara != null)
		{
			ULGUINiagaraComponent niagaraComponent = uiNiagara.NiagaraComponent;
			if (niagaraComponent == null || !((UActorComponent)niagaraComponent).IsActive())
			{
				uiNiagara.SetNiagaraUIActive(true, true);
				uiNiagara.ActivateSystem(true);
			}
		}
	}

	private void RefreshDurability(float hpPercent, bool bPlayBarAnimation = false)
	{
		if (hpPercent <= 0f)
		{
			bool firstTime = CurrentBarPercent > 0f;
			SetBarDirectly(hpPercent);
			OnHpPercentEmpty(firstTime);
		}
		else if (bPlayBarAnimation)
		{
			SetBufferRight(hpPercent);
			PlayBarAnimation(hpPercent);
			LevelSequencePlayer?.StopCurrentSequence(needEvent: true, toLastFrame: true);
			LevelSequencePlayer?.PlayLevelSequenceByName("Increase");
		}
		else
		{
			SetBarDirectly(hpPercent);
		}
		HeadStateData?.SetOriginalHp(GetHp());
	}

	protected override void StopBarLerpAnimation()
	{
		base.StopBarLerpAnimation();
		((UUIItem)GetSprite(1)).SetUIActive(false);
		LevelSequencePlayer?.StopSequenceByKey("Increase", needEvent: true, toLastFrame: true);
	}

	protected override void OnLerpBarBufferPercent(float percent)
	{
		SetBufferLeft(percent);
	}

	private void SetBarDirectly(float hpPercent)
	{
		SetBufferRight(hpPercent);
		SetBufferLeft(hpPercent);
		StopBarLerpAnimation();
	}

	private void SetBufferRight(float hpPercent)
	{
		float fillAmount = 1f - hpPercent;
		UUISprite sprite = GetSprite(1);
		UUISprite? sprite2 = GetSprite(2);
		sprite.SetFillAmount(fillAmount);
		((UUIItem)sprite2).SetStretchRight(BarFullWidth * hpPercent - 2f);
		if (!((UUIItem)sprite).IsUIActiveSelf())
		{
			((UUIItem)sprite).SetUIActive(true);
		}
	}

	private void SetBufferLeft(float hpLerpPercent)
	{
		float num = 1f - hpLerpPercent;
		UUISprite sprite = GetSprite(1);
		UUISprite? sprite2 = GetSprite(2);
		UUISprite sprite3 = GetSprite(3);
		((UUIItem)sprite2).SetStretchLeft(BarFullWidth * num - 2f);
		sprite3.SetFillAmount(num);
		if (!((UUIItem)sprite).IsUIActiveSelf())
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		if (!((UUIItem)sprite3).IsUIActiveSelf())
		{
			((UUIItem)sprite3).SetUIActive(true);
		}
	}

	private void OnHpPercentEmpty(bool firstTime)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		if ((int)HeadStateType == 7)
		{
			if (firstTime)
			{
				GetUiNiagara(6).SetNiagaraUIActive(true, true);
			}
			((UUIItem)GetSprite(0)).SetUIActive(false);
			((UUIItem)GetSprite(3)).SetUIActive(false);
			((UUIItem)GetSprite(1)).SetUIActive(false);
			((UUIItem)GetSprite(4)).SetUIActive(false);
		}
		else if ((int)HeadStateType == 8)
		{
			UUISprite sprite = GetSprite(4);
			if (!((UUIItem)sprite).IsUIActiveSelf())
			{
				((UUIItem)sprite).SetUIActive(true);
			}
			IsWaitingOverHit = true;
		}
	}

	private float GetHpPercent()
	{
		float hp = GetHp();
		float maxHp = GetMaxHp();
		return hp / maxHp;
	}

	protected override float GetMaxHp()
	{
		return HeadStateData.GetMaxDurable();
	}

	protected override float GetHp()
	{
		return HeadStateData.GetDurable();
	}
}
