using System;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarLuPaSlot : SpecialEnergyBarSlot
{
	private int TagCount;

	public void SetTagCount(int tagCount)
	{
		TagCount = tagCount;
		RefreshBarPercent();
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool keyEnable = GetKeyEnable();
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			SpecialEnergyBarSlotItem specialEnergyBarSlotItem = SlotItemList[i];
			if (i < TagCount)
			{
				specialEnergyBarSlotItem.UpdatePercent(curPercent * (float)SlotNum - (float)i, fullEffectEnable: false, ignoreUseEffect: true);
			}
			else
			{
				specialEnergyBarSlotItem.UpdatePercent(curPercent * (float)SlotNum - (float)i, keyEnable, ignoreUseEffect: true);
			}
		}
		int num = (int)Math.Floor(curPercent * (float)SlotNum);
		KeyItem?.RefreshKeyEnable(keyEnable && TagCount < num, isStart);
	}
}
