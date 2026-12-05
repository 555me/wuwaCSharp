using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarMoNingSlot : SpecialEnergyBarSlot
{
	public void SwitchPointColor(bool enhanced)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		int num = (enhanced ? 1 : 0);
		FColor color = FColor.FromHex((Config != null && num < Config.PointColorList.Length) ? Config.PointColorList[num] : "ffffff");
		SlotItemList[0].SetPointColor(in color);
	}
}
