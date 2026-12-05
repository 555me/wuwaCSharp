using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class HonamiStoryView : HonamiStoryViewBase
{
	private enum EComponentType
	{
		DangerBarLeft,
		NormalBarLeft,
		DangerBarRight,
		NormalBarRight,
		HpText,
		NormalItem,
		DangerItem,
		InTween,
		OutTween
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		HpTextType = 4;
		InTweenType = 7;
		OutTweenType = 8;
		DangerPercentConfigId = "HonamiStoryDangerLifeSupportPercent";
		ShowFunctionType = EFunctionType.HonamiStoryLifeSupport;
	}

	protected override void OnRefreshAttribute(float percent, EHpStateType state)
	{
		if (state == EHpStateType.Normal)
		{
			float fillAmount = (percent - DangerPercent) / NormalPercent;
			GetSprite(1).SetFillAmount(fillAmount);
			GetSprite(3).SetFillAmount(fillAmount);
		}
		else
		{
			float fillAmount2 = percent / DangerPercent;
			GetSprite(0).SetFillAmount(fillAmount2);
			GetSprite(2).SetFillAmount(fillAmount2);
		}
	}

	protected override void OnRefreshState(EHpStateType state)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = state == EHpStateType.Normal;
		GetItem(5).SetUIActive(flag);
		GetItem(6).SetUIActive(!flag);
		if (flag)
		{
			UUISprite sprite = GetSprite(0);
			UUISprite? sprite2 = GetSprite(2);
			sprite.SetFillAmount(1f);
			sprite2.SetFillAmount(1f);
			FColor color = FColor.FromHex("#E3F1F5");
			((UUIItem)sprite).SetColor(color);
			((UUIItem)sprite2).SetColor(color);
		}
		else
		{
			GetSprite(1).SetFillAmount(0f);
			GetSprite(3).SetFillAmount(0f);
			FColor color2 = FColor.FromHex("#E5426A");
			((UUIItem)GetSprite(0)).SetColor(color2);
			((UUIItem)GetSprite(2)).SetColor(color2);
		}
	}
}
