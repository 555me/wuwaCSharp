using System;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarMorphJinXi : SpecialEnergyBarMorph
{
	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		if (NiagaraList.Count > 0 && NiagaraList[0] != null)
		{
			((SpecialEnergyBarPointGraduate)BarItem).ReplaceFullEffect(NiagaraList[0]);
		}
	}

	protected override void OnStart()
	{
		base.OnStart();
		int num = Config.SlotNum - 1;
		for (int i = 0; i < num; i++)
		{
			((SpecialEnergyBarPointGraduate)BarItem).SetGraduateItemOffset(i, Config.ExtraFloatParams[i + 1]);
		}
	}

	protected override Type GetSpecialEnergyBarClass()
	{
		return typeof(SpecialEnergyBarPointGraduate);
	}
}
