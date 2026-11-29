using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillItemDynamicEffect(UUINiagara? UiEffect)
{
	private int? LoadDynamicEffectNiagaraHandleId = 0;

	private string? CurrentDynamicEffectPath;

	private int DynamicEffectElementId;

	private string? DynamicEffectColor;

	private string? LoadDynamicEffectPath;

	private float DynamicEffectScale = 1f;

	private Nullable EffectConfig;

	public void CancelLoadDynamicEffectNiagara()
	{
		if (LoadDynamicEffectNiagaraHandleId.HasValue)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadDynamicEffectNiagaraHandleId.Value);
			LoadDynamicEffectNiagaraHandleId = null;
			LoadDynamicEffectPath = null;
		}
	}

	public void RefreshDynamicEffect(Nullable effectConfig)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		EffectConfig = effectConfig;
		string text = null;
		if (effectConfig.HasValue)
		{
			text = GetDynamicEffectPath(effectConfig.Value);
		}
		RefreshDynamicEffectScale(effectConfig);
		if (CurrentDynamicEffectPath == text)
		{
			if (LoadDynamicEffectPath == null)
			{
				RefreshDynamicEffectColor(effectConfig, bReset: true);
			}
			return;
		}
		CancelLoadDynamicEffectNiagara();
		CurrentDynamicEffectPath = text;
		if (CurrentDynamicEffectPath == null)
		{
			SetDynamicEffectVisible(visible: false);
			return;
		}
		LoadDynamicEffectPath = CurrentDynamicEffectPath;
		LoadDynamicEffectNiagaraHandleId = ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(LoadDynamicEffectPath, (Action<UNiagaraSystem, string>)((UNiagaraSystem? effectObject, string _) =>
		{
			LoadDynamicEffectPath = null;
			if (effectObject != null && ((UnrealObject)effectObject).IsValid())
			{
				UUINiagara val = UiEffect;
				if (val != null)
				{
					val.SetNiagaraSystem(effectObject);
					RefreshDynamicEffectColor(EffectConfig);
					SetDynamicEffectVisible(visible: true);
				}
			}
		}), 100, "js_undefined");
	}

	private void RefreshDynamicEffectColor(Nullable optEffectConfig, bool bReset = false)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		if (!optEffectConfig.HasValue)
		{
			return;
		}
		SkillButtonEffect value = optEffectConfig.Value;
		if (value.ElementId == DynamicEffectElementId && value.Color == DynamicEffectColor)
		{
			return;
		}
		Nullable val = null;
		DynamicEffectColor = value.Color;
		if (!string.IsNullOrEmpty(DynamicEffectColor))
		{
			DynamicEffectElementId = 0;
			FColor val2 = FColor.FromHex(DynamicEffectColor);
			val = new FLinearColor(ref val2);
		}
		else
		{
			DynamicEffectElementId = value.ElementId;
			if (DynamicEffectElementId > 0)
			{
				Nullable elementInfo = ElementInfoConfig.Instance.GetElementInfo(DynamicEffectElementId);
				ElementInfo value2 = elementInfo.Value;
				FColor val2 = FColor.FromHex(value2.SkillEffectColor);
				val = new FLinearColor(ref val2);
			}
		}
		UUINiagara val3 = UiEffect;
		if (val.HasValue)
		{
			val3.SetNiagaraVarLinearColor("Color", val.Value);
			return;
		}
		val3.ResetOverrideParameters();
		if (bReset && val3.NiagaraComponent != null)
		{
			((UNiagaraComponent)val3.NiagaraComponent).ResetOverrideParametersAndActivate(true, "");
		}
	}

	protected void RefreshDynamicEffectScale(Nullable effectConfig)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		float num;
		if (!effectConfig.HasValue)
		{
			num = 1f;
		}
		else
		{
			SkillButtonEffect valueOrDefault = effectConfig.GetValueOrDefault();
			num = valueOrDefault.Scale;
		}
		float num2 = num;
		if (DynamicEffectScale != num2)
		{
			DynamicEffectScale = num2;
			UUINiagara? val = UiEffect;
			if (val != null)
			{
				((UUIItem)val).SetUIItemScale(new FVector(num2));
			}
		}
	}

	public void SetDynamicEffectVisible(bool visible)
	{
		UUINiagara val = UiEffect;
		if (val == null)
		{
			return;
		}
		if (visible)
		{
			if (!((UUIItem)val).bIsUIActive)
			{
				((UUIItem)val).SetUIActive(true);
				val.ActivateSystem(true);
			}
			else
			{
				val.ActivateSystem(true);
			}
		}
		else if (((UUIItem)val).bIsUIActive)
		{
			((UUIItem)val).SetUIActive(false);
		}
	}

	protected string? GetDynamicEffectPath(in SkillButtonEffect effectConfig)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SkillButtonEffect val = effectConfig;
		string niagaraPath = val.NiagaraPath;
		if (string.IsNullOrEmpty(niagaraPath))
		{
			return null;
		}
		return niagaraPath;
	}

	public void Reset()
	{
		CancelLoadDynamicEffectNiagara();
		if (DynamicEffectElementId != 0 || DynamicEffectColor != null)
		{
			UUINiagara? val = UiEffect;
			if (val != null)
			{
				val.ResetOverrideParameters();
			}
			DynamicEffectElementId = 0;
			DynamicEffectColor = null;
		}
	}
}
