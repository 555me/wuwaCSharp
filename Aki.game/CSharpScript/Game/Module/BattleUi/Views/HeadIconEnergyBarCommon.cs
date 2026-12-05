using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class HeadIconEnergyBarCommon : HeadIconEnergyBarBase
{
	private enum EChildType
	{
		BarItem,
		BarSprite,
		BarLightItem,
		AniBurstIn,
		AniBurstOut,
		AniAbsorb
	}

	private float LastPercent;

	private float NextAbsorbAniTime;

	private bool IsFull;

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		InitTweenAnim(3);
		InitTweenAnim(4);
		InitTweenAnim(5);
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
				PlayTweenAnim(5);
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
				StopTweenAnim(4);
				PlayTweenAnim(3);
			}
			else
			{
				StopTweenAnim(3);
				PlayTweenAnim(4);
			}
		}
	}
}
