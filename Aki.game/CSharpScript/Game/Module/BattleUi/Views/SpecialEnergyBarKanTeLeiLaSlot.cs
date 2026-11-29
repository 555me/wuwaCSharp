namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarKanTeLeiLaSlot : SpecialEnergyBarSlot
{
	public bool FullEffectForceDisable;

	protected override void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool keyEnable = GetKeyEnable();
		bool fullEffectEnable = !FullEffectForceDisable && keyEnable;
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			SlotItemList[i].UpdatePercent(curPercent * (float)SlotNum - (float)i, fullEffectEnable);
		}
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}
}
