using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarXuanlingSlot : SpecialEnergyBarSlot
{
	private const int KEY_ACTION_SP_ENERGY_NOT_FULL = 0;

	private const int KEY_ACTION_SP_ENERGY_FULL = 1;

	private const int TOTAL_EFFECT_POINT_NUM = 41;

	private bool IsSpEnergyFull;

	protected override void OnStart()
	{
		OverrideColor = true;
		SetUseEffectMode(EUseEffectMode.EnergyDecreaseSegment);
		base.OnStart();
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			SpecialEnergyBarSlotItem specialEnergyBarSlotItem = SlotItemList[i];
			float percent = Math.Max(0f, Math.Min(1f, curPercent));
			float discreteEffectPercent = GetDiscreteEffectPercent(percent);
			specialEnergyBarSlotItem.UpdatePercentWithFullEffect(discreteEffectPercent, discreteEffectPercent, isStart);
		}
		KeyItem?.RefreshKeyEnable(GetKeyEnable(), isStart);
	}

	private float GetDiscreteEffectPercent(float percent)
	{
		return (float)Math.Ceiling(Math.Max(0f, Math.Min(1f, percent)) * 41f) / 41f;
	}

	protected override bool GetKeyEnable()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (IsSpEnergyFull)
		{
			return base.GetKeyEnable();
		}
		if ((AttributeComponent?.GetCurrentValue(AttributeId) ?? 0f) <= 0f)
		{
			return false;
		}
		return base.GetKeyEnable();
	}

	public void SetKeyActionBySpEnergy(bool isFull, bool isStart = false)
	{
		if (IsSpEnergyFull == isFull && !isStart)
		{
			return;
		}
		IsSpEnergyFull = isFull;
		int action = (isFull ? 1 : 0);
		List<SpecialEnergyBarKeyInfo> list = new List<SpecialEnergyBarKeyInfo>();
		foreach (SpecialEnergyBarKeyInfo keyInfo in Config.KeyInfoList)
		{
			list.Add(new SpecialEnergyBarKeyInfo
			{
				Action = action,
				ActionType = keyInfo.ActionType
			});
		}
		KeyItem?.SwitchToKeyInfoList(list);
		KeyItem?.RefreshKeyEnable(GetKeyEnable(), isStart);
	}
}
