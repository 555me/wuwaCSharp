using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

public class DropCatchGameplayDropItemFxView : DropCatchGameplayPoolPanelBase
{
	private readonly int RECYCLE_TIME = 2000;

	private TimerHandle? TimerHandle;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUINiagara)),
			(1, typeof(UUINiagara)),
			(2, typeof(UUINiagara)),
			(3, typeof(UUINiagara))
		};
	}

	protected override void OnBeforeShow()
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		ClearTimer();
		UUINiagara? uiNiagara = GetUiNiagara(0);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
		UUINiagara? uiNiagara2 = GetUiNiagara(1);
		if (uiNiagara2 != null)
		{
			((UUIItem)uiNiagara2).SetUIActive(false);
		}
		UUINiagara? uiNiagara3 = GetUiNiagara(2);
		if (uiNiagara3 != null)
		{
			((UUIItem)uiNiagara3).SetUIActive(false);
		}
		UUINiagara? uiNiagara4 = GetUiNiagara(3);
		if (uiNiagara4 != null)
		{
			((UUIItem)uiNiagara4).SetUIActive(false);
		}
		IDropCatchGameplayDropItemFxViewParams dropCatchGameplayDropItemFxViewParams = OpenParam as IDropCatchGameplayDropItemFxViewParams;
		InitPos(dropCatchGameplayDropItemFxViewParams.Pos);
		switch (dropCatchGameplayDropItemFxViewParams.Type)
		{
		case EDropCatchDropItemNiagaraType.Nor:
		{
			UUINiagara? uiNiagara8 = GetUiNiagara(0);
			if (uiNiagara8 != null)
			{
				((UUIItem)uiNiagara8).SetUIActive(true);
			}
			break;
		}
		case EDropCatchDropItemNiagaraType.Mid:
		{
			UUINiagara? uiNiagara6 = GetUiNiagara(1);
			if (uiNiagara6 != null)
			{
				((UUIItem)uiNiagara6).SetUIActive(true);
			}
			break;
		}
		case EDropCatchDropItemNiagaraType.High:
		{
			UUINiagara? uiNiagara7 = GetUiNiagara(2);
			if (uiNiagara7 != null)
			{
				((UUIItem)uiNiagara7).SetUIActive(true);
			}
			break;
		}
		case EDropCatchDropItemNiagaraType.Bad:
		{
			UUINiagara? uiNiagara5 = GetUiNiagara(3);
			if (uiNiagara5 != null)
			{
				((UUIItem)uiNiagara5).SetUIActive(true);
			}
			break;
		}
		}
		TimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			OnRecycle?.Invoke(this);
		}), (float)RECYCLE_TIME, (Stat)null, (string)null, true, 1f);
	}

	protected void InitPos(Vector2D pos)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		GetRootItem().SetAnchorOffset(pos.ToUeVector2D(false));
	}

	private void ClearTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(TimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
		}
		TimerHandle = null;
	}

	protected override void OnBeforeDestroy()
	{
		ClearTimer();
	}
}
