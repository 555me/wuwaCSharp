namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarSuisuiEnhancedStateSlot : SpecialEnergyBarSlot
{
	protected override void OnStart()
	{
		base.OnStart();
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			slotItem.SetFullEffectPercent(1f);
		}
	}
}
