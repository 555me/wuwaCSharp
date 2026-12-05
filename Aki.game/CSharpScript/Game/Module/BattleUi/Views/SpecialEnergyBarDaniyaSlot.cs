namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarDaniyaSlot : SpecialEnergyBarSlot
{
	public bool StateA;

	private bool IsKeyEnable;

	protected override bool GetKeyEnable()
	{
		return IsKeyEnable;
	}

	public void RefreshSlotKeyEnable(bool enable, bool bForce = false)
	{
		if ((enable != IsKeyEnable) | bForce)
		{
			IsKeyEnable = enable;
			KeyItem?.RefreshKeyEnable(enable, bForce);
		}
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool keyEnable = GetKeyEnable();
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			SpecialEnergyBarSlotItem specialEnergyBarSlotItem = SlotItemList[i];
			float num = curPercent * (float)SlotNum - (float)i;
			if (StateA)
			{
				specialEnergyBarSlotItem.UpdatePercent(num, curPercent >= 1f);
				specialEnergyBarSlotItem.SetBarPercent(num);
			}
			else
			{
				specialEnergyBarSlotItem.UpdatePercentWithFullEffect(num, num % 1.001f * 0.41f, isStart: false);
				specialEnergyBarSlotItem.UpdatePercent(num, fullEffectEnable: false);
			}
		}
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}
}
