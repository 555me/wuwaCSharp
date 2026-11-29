using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarZanniSlot : SpecialEnergyBarSlot
{
	public UUIItem? BottomLineLight;

	public readonly List<UUIItem> DarkItemList = new List<UUIItem>();

	public bool FullEffectWhenEnable;

	private int State;

	protected override void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		if (FullEffectWhenEnable)
		{
			bool keyEnable = GetKeyEnable();
			for (int i = 0; i < SlotItemList.Count; i++)
			{
				SpecialEnergyBarSlotItem specialEnergyBarSlotItem = SlotItemList[i];
				float percent = curPercent * (float)SlotNum - (float)i;
				specialEnergyBarSlotItem.UpdatePercentWithFullEffectEnable(percent, keyEnable, isStart);
			}
			KeyItem?.RefreshKeyEnable(keyEnable, isStart);
			return;
		}
		base.RefreshBarPercent(isStart);
		int state = 0;
		if (curPercent <= 0f)
		{
			state = -1;
		}
		else if (curPercent >= 1f)
		{
			state = 1;
		}
		SetState(state, isStart);
	}

	private void SetState(int state, bool isStart = false)
	{
		if (State == state && !isStart)
		{
			return;
		}
		State = state;
		UUIItem? bottomLineLight = BottomLineLight;
		if (bottomLineLight != null)
		{
			bottomLineLight.SetUIActive(State == 1);
		}
		foreach (UUIItem darkItem in DarkItemList)
		{
			darkItem.SetUIActive(State != -1);
		}
	}
}
