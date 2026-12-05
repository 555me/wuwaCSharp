using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class GuardianHeadState : HeadStateViewBase
{
	private enum EChildComponentType
	{
		HpBarSprite,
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

	protected override void ActiveBattleHeadState(HeadStateData headStateData)
	{
		base.ActiveBattleHeadState(headStateData);
		RefreshHp();
		RefreshHpColor();
	}

	protected override void OnStart()
	{
		HpParentWidth = ((UUIItem)GetSprite(2)).GetParentAsUIItem().GetWidth();
	}

	protected override string GetResourceId()
	{
		return "UiItem_GuardianState_Prefab";
	}

	protected override void OnHealthChanged()
	{
		RefreshHp(bPlayBarAnimation: true);
	}

	public void RefreshHp(bool bPlayBarAnimation = false)
	{
		(float hp, float maxHp) hpAndMaxHp = GetHpAndMaxHp();
		float item = hpAndMaxHp.hp;
		float item2 = hpAndMaxHp.maxHp;
		float num = item / item2;
		SetHpBarPercent(num);
		if (bPlayBarAnimation)
		{
			PlayBarAnimation(num);
		}
		else
		{
			StopBarLerpAnimation();
		}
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

	private void RefreshHpColor()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		string hpColor = GetHpColor();
		if (!string.IsNullOrEmpty(hpColor))
		{
			FColor color = FColor.FromHex(hpColor);
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				((UUIItem)sprite).SetColor(color);
			}
		}
	}

	protected override void RefreshOnCampChanged()
	{
		RefreshHpColor();
	}
}
