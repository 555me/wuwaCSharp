namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarJiaBeiLiNaMorphSlot : SpecialEnergyBarSlot
{
	protected override void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		SlotItemList[0].UpdatePercentWithFullEffect(curPercent, curPercent, isStart);
	}
}
