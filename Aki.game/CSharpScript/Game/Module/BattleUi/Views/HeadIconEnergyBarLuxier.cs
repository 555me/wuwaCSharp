using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class HeadIconEnergyBarLuxier : HeadIconEnergyBarBase
{
	private enum EChildType
	{
		PnlBarNor,
		BarNor
	}

	private readonly SpecialEnergyBarPercentMachinePro DragonHpPercentMachine = new SpecialEnergyBarPercentMachinePro();

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if ((int)AttributeId == 147)
		{
			MaxAttributeId = (EAttributeType)146;
		}
	}

	protected override void OnStart()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (Config.HasValue)
		{
			HeadIconEnergyBar value = Config.Value;
			if (value.ParamsLength > 0)
			{
				SpecialEnergyBarPercentMachinePro dragonHpPercentMachine = DragonHpPercentMachine;
				value = Config.Value;
				dragonHpPercentMachine.Init(0f, value.Params(0));
			}
		}
		RefreshDragonHp(isForced: true);
	}

	public override void Tick(float delta)
	{
		if (IsShowOrShowing && DragonHpPercentMachine.Update(delta))
		{
			RefreshDragonHpBar();
		}
	}

	protected override void OnBeforeShow()
	{
		RefreshDragonHp(isForced: true);
		AddEvents();
	}

	protected override void OnBeforeHide()
	{
		RemoveEvents();
	}

	protected override void OnAttributeChanged()
	{
		RefreshDragonHp();
	}

	protected override void OnMaxAttributeChanged()
	{
		RefreshDragonHp();
	}

	private void RefreshDragonHp(bool isForced = false)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		float num = AttributeComponent?.GetCurrentValue(AttributeId) ?? 0f;
		float num2 = AttributeComponent?.GetCurrentValue(MaxAttributeId) ?? 0f;
		float num3 = 0f;
		if (num2 > 0f)
		{
			num3 = Math.Clamp(num / num2, 0f, 1f);
		}
		float targetPercent = DragonHpPercentMachine.GetTargetPercent();
		if (isForced || num3 != targetPercent)
		{
			DragonHpPercentMachine.SetTargetPercent(num3, isForced);
			if (isForced)
			{
				RefreshDragonHpBar();
			}
		}
	}

	private void RefreshDragonHpBar()
	{
		float curPercent = DragonHpPercentMachine.GetCurPercent();
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			sprite.SetFillAmount(curPercent);
		}
	}
}
