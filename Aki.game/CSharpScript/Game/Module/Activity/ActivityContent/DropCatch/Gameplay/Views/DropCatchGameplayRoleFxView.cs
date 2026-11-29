using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

public class DropCatchGameplayRoleFxView : UiPanelBase
{
	private readonly float TWEENTIME = 0.4f;

	private ULTweener? Tweener;

	private FLTweenFloatSetterDynamic? Delegate;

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

	protected override void OnStart()
	{
		ResetView();
		Delegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(OnTweenUpdate));
	}

	public void PlayShield()
	{
		UUINiagara? uiNiagara = GetUiNiagara(0);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(true);
		}
		PlayShieldTween(0f, 1f, TWEENTIME, (LTweenEase)12);
	}

	public void PlayAdd()
	{
		UUINiagara? uiNiagara = GetUiNiagara(1);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(true);
		}
		UUINiagara? uiNiagara2 = GetUiNiagara(1);
		if (uiNiagara2 != null)
		{
			uiNiagara2.ActivateSystem(true);
		}
	}

	public void PlayShieldEnd()
	{
		PlayShieldTween(1f, 0f, TWEENTIME, (LTweenEase)12, () =>
		{
			UUINiagara? uiNiagara = GetUiNiagara(0);
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetUIActive(false);
			}
		});
	}

	public void PlaySpeedUp()
	{
		UUINiagara? uiNiagara = GetUiNiagara(3);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(true);
		}
		UUINiagara? uiNiagara2 = GetUiNiagara(3);
		if (uiNiagara2 != null)
		{
			uiNiagara2.ActivateSystem(true);
		}
	}

	public void HideSpeedUp()
	{
		UUINiagara? uiNiagara = GetUiNiagara(3);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
	}

	private void OnTweenUpdate(float value)
	{
		UUINiagara? uiNiagara = GetUiNiagara(0);
		if (uiNiagara != null)
		{
			uiNiagara.SetNiagaraVarFloat("Dissolve", value);
		}
	}

	private void PlayShieldTween(float startValue, float endValue, float tweenTime, LTweenEase tweenEase, Action? callback = null)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		KillTweener();
		Tweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, Delegate, startValue, endValue, tweenTime, 0f, tweenEase);
		Tweener.OnCompleteCallBack.Bind((Action)(() =>
		{
			callback?.Invoke();
		}));
	}

	private void KillTweener()
	{
		if (Tweener != null)
		{
			Tweener.Kill(false);
			Tweener = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		KillTweener();
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(OnTweenUpdate));
	}

	public void ResetView()
	{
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
	}
}
