using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarXinYueHuSlot : SpecialEnergyBarSlot
{
	public Action<int, float>? PercentCallback;

	public int Index;

	protected override void OnStart()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		OverrideColor = true;
		base.OnStart();
		FColor color = FColor.FromHex(Config.EffectColor);
		FLinearColor color2 = new FLinearColor(ref color);
		FColor color3 = color;
		if (!string.IsNullOrEmpty(Config.PointColor))
		{
			color3 = FColor.FromHex(Config.PointColor);
		}
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			slotItem.SetFullEffectPercent(1f);
			slotItem.SetBarColor(in color);
			slotItem.SetPointColor(in color3);
			slotItem.SetBgAndUseEffectColor(in color2);
		}
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		base.RefreshBarPercent(isStart);
		float curPercent = PercentMachine.GetCurPercent();
		PercentCallback?.Invoke(Index, curPercent);
	}
}
