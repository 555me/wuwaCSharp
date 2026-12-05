using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarXiangLiYao : SpecialEnergyBarMorph
{
	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		UNiagaraSystem valueOrDefault = ListExtensions.GetValueOrDefault<UNiagaraSystem>((IReadOnlyList<UNiagaraSystem>)NiagaraList, 0);
		if (valueOrDefault != null)
		{
			SpecialEnergyBarSlot obj = BarItem as SpecialEnergyBarSlot;
			obj.ReplaceFullEffect(valueOrDefault);
			obj.UpdateFullEffectOffsetBySlotWidth();
		}
	}

	protected override Type GetSpecialEnergyBarClass()
	{
		return typeof(SpecialEnergyBarSlot);
	}
}
