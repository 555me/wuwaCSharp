namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarLuxierBurstSlot : SpecialEnergyBarSlot
{
	private const int TOTAL_EFFECT_POINT_NUM = 17;

	protected override void OnStart()
	{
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
			float percent = curPercent * (float)SlotNum - (float)i;
			specialEnergyBarSlotItem.UpdatePercentWithFullEffectByPoint(percent, 17, isStart);
		}
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}
}
