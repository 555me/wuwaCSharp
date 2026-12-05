using System;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarMorphPlayUse : SpecialEnergyBarMorph
{
	protected override Type GetSpecialEnergyBarClass()
	{
		return typeof(SpecialEnergyBarSlotPlayUse);
	}
}
