using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class HonamiStoryMainQuestView : HonamiStoryViewBase
{
	private enum EComponentType
	{
		BarLeft,
		BarRight,
		HpText,
		NormalItem,
		DangerItem,
		SliderLeft,
		SliderRight,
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
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISliderComponent));
		num2++;
		span[num2] = (6, typeof(UUISliderComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		HpTextType = 2;
		InTweenType = 7;
		OutTweenType = 8;
		DangerPercentConfigId = "HonamiStoryMainQuestDangerLifeSupportPercent";
		ShowFunctionType = EFunctionType.HonamiStoryMainQuestLifeSupport;
		HideFunctionType = EFunctionType.HonamiStoryLifeSupport;
	}

	protected override void OnStart()
	{
		base.OnStart();
		GetSlider(5).SetValue(DangerPercent, true);
		GetSlider(6).SetValue(DangerPercent, true);
	}

	protected override void OnRefreshAttribute(float percent, EHpStateType state)
	{
		GetSprite(0).SetFillAmount(percent);
		GetSprite(1).SetFillAmount(percent);
	}

	protected override void OnRefreshState(EHpStateType state)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = state == EHpStateType.Normal;
		GetItem(3).SetUIActive(flag);
		GetItem(4).SetUIActive(!flag);
		FColor color = FColor.FromHex(flag ? "#E3F1F5" : "#E5426A");
		((UUIItem)GetSprite(0)).SetColor(color);
		((UUIItem)GetSprite(1)).SetColor(color);
	}
}
