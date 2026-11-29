using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarAnnaScytheSlot : SpecialEnergyBarSlot
{
	private const float EFFECT_BASE_PERCENT = 0.3902439f;

	private const int KEY_ACTION_TYPE_ROSE_ENERGY_FULL = 6;

	private const int KEY_ACTION_TYPE_ROSE_ENERGY_NOT_FULL = 4;

	private bool IsRoseEnergyFull;

	protected override void OnStart()
	{
		ForceEffectBasePercent = 0.3902439f;
		SetUseEffectMode(EUseEffectMode.EnergyDecreaseSegment);
		base.OnStart();
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool keyEnable = GetKeyEnable();
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			SpecialEnergyBarSlotItem specialEnergyBarSlotItem = SlotItemList[i];
			float num = Math.Clamp(curPercent * (float)SlotNum - (float)i, 0f, 1f);
			specialEnergyBarSlotItem.UpdatePercentWithFullEffect(num, num * 0.3902439f, isStart);
		}
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}

	protected override bool GetKeyEnable()
	{
		if (PercentMachine.GetCurPercent() > 0f)
		{
			return true;
		}
		if (IsRoseEnergyFull)
		{
			return true;
		}
		return false;
	}

	public void SetKeyAction(bool isFull, bool isStart = false)
	{
		if (IsRoseEnergyFull != isFull || isStart)
		{
			IsRoseEnergyFull = isFull;
			int actionType = (isFull ? 6 : 4);
			List<SpecialEnergyBarKeyInfo> list = new List<SpecialEnergyBarKeyInfo>();
			list.Add(new SpecialEnergyBarKeyInfo
			{
				Action = 0,
				ActionType = actionType
			});
			KeyItem?.SwitchToKeyInfoList(list);
			KeyItem?.RefreshKeyEnable(GetKeyEnable(), isStart);
		}
	}
}
