using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class DurabilityHeadState : HeadStateViewBase
{
	private enum EChildComponentType
	{
		NormalHpBarSprite,
		BarBufferSprite,
		HpLight
	}

	private float HpParentWidth;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_DestructionState_Prefab";
	}

	protected override void ActiveBattleHeadState(HeadStateData headStateData)
	{
		base.ActiveBattleHeadState(headStateData);
		if (headStateData.OriginalHp.HasValue)
		{
			CurrentBarPercent = headStateData.OriginalHp.Value / GetMaxHp();
		}
		RefreshDurability(bPlayBarAnimation: true);
	}

	protected override void OnStart()
	{
		HpParentWidth = ((UUIItem)GetSprite(2)).GetParentAsUIItem().GetWidth();
	}

	protected override void BindCallback()
	{
		base.BindCallback();
		HeadStateData.BindOnSceneItemDurabilityChange(OnSceneItemDurabilityChange);
	}

	private void OnSceneItemDurabilityChange(int durability)
	{
		RefreshDurability(bPlayBarAnimation: true);
	}

	private void RefreshDurability(bool bPlayBarAnimation = false)
	{
		float hp = GetHp();
		float maxHp = GetMaxHp();
		float num = hp / maxHp;
		SetHpBarPercent(num);
		if (bPlayBarAnimation)
		{
			PlayBarAnimation(num);
		}
		else
		{
			StopBarLerpAnimation();
		}
		HeadStateData?.SetOriginalHp(hp);
	}

	private void SetHpBarPercent(float percent)
	{
		GetSprite(0).SetFillAmount(percent);
	}

	protected override void OnBeginBarAnimation(float hpPercent)
	{
		SetBarBufferPercent(hpPercent);
	}

	protected override void StopBarLerpAnimation()
	{
		base.StopBarLerpAnimation();
		((UUIItem)GetSprite(1)).SetUIActive(false);
	}

	protected override void OnLerpBarBufferPercent(float percent)
	{
		SetBarBufferPercent(percent);
	}

	private void SetBarBufferPercent(float percent)
	{
		UUISprite sprite = GetSprite(1);
		sprite.SetFillAmount(percent);
		if (!((UUIItem)sprite).IsUIActiveSelf())
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		UUISprite? sprite2 = GetSprite(2);
		((UUIItem)sprite2).SetStretchLeft(HpParentWidth * CurrentBarPercent - 2f);
		((UUIItem)sprite2).SetStretchRight(HpParentWidth * (1f - percent) - 2f);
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
