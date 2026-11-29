using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarFeibiSlot : SpecialEnergyBarSlot
{
	private const float EFFECT_BASE_PERCENT = 0.46341464f;

	private const int TOTAL_POINT_NUM = 19;

	private const float CHANGE_EFFECT_OFFSET_X = 184.5f;

	private const float CHANGE_EFFECT_WIDTH = 369f;

	private readonly float[] LastPercent = new float[2];

	protected override void OnStart()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(Config?.EffectColor))
		{
			FColor color = FColor.FromHex(Config.EffectColor);
			FLinearColor color2 = new FLinearColor(ref color);
			foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
			{
				slotItem.SetBarColor(in color);
				slotItem.SetChangeEffectColor(in color2);
			}
		}
		base.OnStart();
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool keyEnable = GetKeyEnable();
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			SpecialEnergyBarSlotItem specialEnergyBarSlotItem = SlotItemList[i];
			float x = MathF.Floor((2f * curPercent - (float)i) * 19f) / 19f;
			x = MathF.Max(x, 0f);
			x = MathF.Min(x, 1f);
			float num = x * 0.46341464f;
			specialEnergyBarSlotItem.UpdatePercentWithFullEffect(x, num, isStart);
			if (LastPercent[i] > num && !isStart)
			{
				specialEnergyBarSlotItem.SetChangeEffectOffsetX(184.5f + 369f * num);
				specialEnergyBarSlotItem.PlayChangeEffectWithPercent(LastPercent[i] - num);
			}
			LastPercent[i] = num;
		}
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}
}
