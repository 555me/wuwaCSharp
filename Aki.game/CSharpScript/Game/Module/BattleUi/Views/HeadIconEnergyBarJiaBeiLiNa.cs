using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class HeadIconEnergyBarJiaBeiLiNa : HeadIconEnergyBarBase
{
	private enum EChildType
	{
		BarItem,
		BarSprite,
		BarLightItem,
		FullItem,
		FullBarSprite,
		AniBurstOut,
		AniBurstIn,
		AniAbsorb
	}

	private float LastPercent;

	private float NextAbsorbAniTime;

	private bool IsFull;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		InitTweenAnim(6);
		InitTweenAnim(5);
		InitTweenAnim(7);
		LastPercent = PercentMachine.GetCurPercent();
		RefreshBarPercent(bForce: true);
	}

	protected override void OnTargetPercentChanged()
	{
		float targetPercent = PercentMachine.GetTargetPercent();
		if (targetPercent > LastPercent)
		{
			PlayAbsorbAni();
		}
		LastPercent = targetPercent;
	}

	protected override void OnBarPercentChanged()
	{
		RefreshBarPercent();
	}

	private void RefreshBarPercent(bool bForce = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			sprite.SetFillAmount(curPercent);
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetAnchorOffsetX(116f * (curPercent - 0.5f));
		}
		SetIsFull(curPercent >= 1f, bForce);
	}

	private void PlayAbsorbAni()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (PlayIncreaseEffect)
		{
			float num = (float)Time.Instance.NowSeconds;
			if (!(num <= NextAbsorbAniTime))
			{
				HeadIconEnergyBar value = Config.Value;
				NextAbsorbAniTime = num + value.EffectCd;
				PlayTweenAnim(7);
			}
		}
	}

	private void SetIsFull(bool isFull, bool bForce = false)
	{
		if (IsFull != isFull || bForce)
		{
			IsFull = isFull;
			if (IsFull)
			{
				StopTweenAnim(5);
				PlayTweenAnim(6);
			}
			else
			{
				StopTweenAnim(6);
				PlayTweenAnim(5);
			}
		}
	}
}
