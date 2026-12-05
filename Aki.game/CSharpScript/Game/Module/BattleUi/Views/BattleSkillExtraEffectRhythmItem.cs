using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillExtraEffectRhythmItem : BattleSkillExtraEffectItem
{
	private enum EChildType
	{
		Effect
	}

	private BattleUiNiagaraItem? EffectItem;

	public override void Init(UUIItem rootUiItem)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CreateByResourceIdAsync("UiItem_FightBtnRhythm", rootUiItem));
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		EffectItem = new BattleUiNiagaraItem(GetUiNiagara(0));
		if (ExtraEffectDuration > 0f)
		{
			EffectItem.Duration = ExtraEffectDuration * (float)TimeUtil.Instance.InverseMillisecond;
		}
		base.OnStart();
	}

	protected override void OnRefresh()
	{
		EffectItem?.Play();
	}

	public override void Stop()
	{
		EffectItem?.Stop();
	}
}
