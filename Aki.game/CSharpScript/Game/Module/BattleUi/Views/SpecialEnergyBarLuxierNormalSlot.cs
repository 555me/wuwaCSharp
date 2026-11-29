namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarLuxierNormalSlot : SpecialEnergyBarSlot
{
	private const float ONE_SLOT_BELOW_FULL_PERCENT = 0.9756098f;

	protected override void RefreshBarPercent(bool isStart = false)
	{
		float num = PercentMachine.GetCurPercent();
		if (num > 0.9756098f && num < 1f)
		{
			num = 0.9756098f;
		}
		bool keyEnable = GetKeyEnable();
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			SlotItemList[i].UpdatePercent(num * (float)SlotNum - (float)i, keyEnable);
		}
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}
}
