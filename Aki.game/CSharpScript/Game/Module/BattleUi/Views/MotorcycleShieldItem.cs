using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MotorcycleShieldItem : UiPanelBase
{
	private enum EChildType
	{
		BarSprite,
		BreakEffect
	}

	private const int BREAK_ANIM_TIME = 900;

	private UUISprite? BarSprite;

	private UUINiagara? BreakEffect;

	private bool IsPlayingBreakEffect;

	private TimerHandle? BreakEffectTimer;

	private readonly MotorcycleShieldPercentMachine PercentMachine = new MotorcycleShieldPercentMachine();

	public bool ExistShield;

	public Action? ExistShieldChanged;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		PercentMachine.Duration = 200;
		BarSprite = GetSprite(0);
		BreakEffect = GetUiNiagara(1);
		((UUIItem)BreakEffect).SetUIActive(false);
		RefreshBar(isStart: true);
		AddEvents();
	}

	protected override void OnAfterHide()
	{
		base.OnAfterHide();
		StopBreakEffect();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEvents();
		SetExistShield(existShield: false);
		ExistShieldChanged = null;
	}

	private void AddEvents()
	{
		FormationAttributeController.Instance.AddValueListener(EFormationAttributeId.MotorcycleShield, OnMotorcycleShieldChanged);
		FormationAttributeController.Instance.AddMaxListener(EFormationAttributeId.MotorcycleShield, OnMotorcycleShieldChanged);
	}

	private void RemoveEvents()
	{
		FormationAttributeController.Instance.RemoveValueListener(EFormationAttributeId.MotorcycleShield, OnMotorcycleShieldChanged);
		FormationAttributeController.Instance.RemoveMaxListener(EFormationAttributeId.MotorcycleShield, OnMotorcycleShieldChanged);
	}

	private void OnMotorcycleShieldChanged(EFormationAttributeId attributeId, float newValue, float oldValue)
	{
		RefreshBar();
	}

	private void RefreshBar(bool isStart = false)
	{
		float value = FormationAttributeController.Instance.GetValue(EFormationAttributeId.MotorcycleShield);
		float max = FormationAttributeController.Instance.GetMax(EFormationAttributeId.MotorcycleShield);
		float num = ((max > 0f) ? (value / max) : 0f);
		if (isStart)
		{
			PercentMachine.Init(num);
			SetBarPercent(PercentMachine.GetCurPercent());
		}
		else
		{
			if (PercentMachine.GetTargetPercent() == 0f && PercentMachine.GetCurPercent() != 0f && num > 0f)
			{
				PercentMachine.Init(0f);
				PlayBreakEffect();
			}
			PercentMachine.SetTargetPercent(num);
		}
		SetExistShield(num > 0f);
	}

	private void SetExistShield(bool existShield)
	{
		if (ExistShield != existShield)
		{
			ExistShield = existShield;
			ExistShieldChanged?.Invoke();
		}
	}

	private void SetBarPercent(float percent)
	{
		UUISprite? barSprite = BarSprite;
		if (barSprite != null)
		{
			barSprite.SetFillAmount(percent);
		}
	}

	private void PlayBreakEffect()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		if (IsPlayingBreakEffect)
		{
			return;
		}
		IsPlayingBreakEffect = true;
		UUINiagara? breakEffect = BreakEffect;
		if (breakEffect != null)
		{
			((UUIItem)breakEffect).SetUIActive(true);
		}
		BreakEffectTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			BreakEffectTimer = null;
			IsPlayingBreakEffect = false;
			UUINiagara? breakEffect2 = BreakEffect;
			if (breakEffect2 != null)
			{
				((UUIItem)breakEffect2).SetUIActive(false);
			}
		}), 900f, (Stat)null, (string)null, true, 1f);
	}

	private void StopBreakEffect()
	{
		if (IsPlayingBreakEffect)
		{
			IsPlayingBreakEffect = false;
			if (BreakEffectTimer != null)
			{
				TimerSystem.Instance.Remove(BreakEffectTimer);
				BreakEffectTimer = null;
			}
			UUINiagara? breakEffect = BreakEffect;
			if (breakEffect != null)
			{
				((UUIItem)breakEffect).SetUIActive(false);
			}
		}
	}

	public void Tick(float delta)
	{
		if (PercentMachine.Update(delta))
		{
			float curPercent = PercentMachine.GetCurPercent();
			SetBarPercent(curPercent);
			if (curPercent == 0f)
			{
				PlayBreakEffect();
			}
		}
	}
}
