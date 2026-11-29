using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleTowerButton : BattleEntranceButton
{
	private enum EChildType
	{
		Button,
		RedDotItem,
		NiagaraItem1,
		NiagaraItem2
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((2, typeof(UUINiagara)));
		ComponentRegisterInfos.Add((3, typeof(UUINiagara)));
	}

	protected void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnTowerGuideClose, (Action)OnTowerGuideClose);
	}

	protected void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnTowerGuideClose, (Action)OnTowerGuideClose);
	}

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		AddEvents();
	}

	public override void Reset()
	{
		RemoveEvents();
		base.Reset();
	}

	private void OnTowerGuideClose()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		UUINiagara? uiNiagara = GetUiNiagara(2);
		if (uiNiagara != null)
		{
			uiNiagara.SetNiagaraUIActive(false, true);
		}
		UUINiagara? uiNiagara2 = GetUiNiagara(3);
		if (uiNiagara2 != null)
		{
			uiNiagara2.SetNiagaraUIActive(false, true);
		}
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			UUINiagara? uiNiagara3 = GetUiNiagara(2);
			if (uiNiagara3 != null)
			{
				uiNiagara3.SetNiagaraUIActive(true, true);
			}
			UUINiagara? uiNiagara4 = GetUiNiagara(3);
			if (uiNiagara4 != null)
			{
				uiNiagara4.SetNiagaraUIActive(true, true);
			}
		}), (Stat)null, (string)null);
	}
}
