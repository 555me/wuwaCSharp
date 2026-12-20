using System;
using Aki.Config;
using UnrealEngine;

public class DamageViewData
{
	public int ConfigId;

	public Nullable DamageTextConfig;

	public float MinRandomOffsetX;

	public float MinRandomOffsetY;

	public float MaxRandomOffsetX;

	public float MaxRandomOffsetY;

	public Nullable TextColor;

	public Nullable CriticalTextColor;

	public Nullable StrokeColor;

	public Nullable CriticalStrokeColor;

	public string CriticalNiagaraPath = "";

	public int CriticalNiagaraId = -1;

	public int TextUiType;

	public void Initialize(DamageText damageTextConfig)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = damageTextConfig.Id;
		DamageTextConfig = damageTextConfig;
		CriticalNiagaraPath = damageTextConfig.CritNiagaraPath;
		MinRandomOffsetX = damageTextConfig.MinDeviationX;
		MinRandomOffsetY = damageTextConfig.MinDeviationY;
		MaxRandomOffsetX = damageTextConfig.MaxDeviationX;
		MaxRandomOffsetY = damageTextConfig.MaxDeviationX;
		TextColor = FColor.FromHex(damageTextConfig.TextColor);
		CriticalTextColor = FColor.FromHex(damageTextConfig.CritTextColor);
		StrokeColor = FColor.FromHex(damageTextConfig.StrokeColor);
		CriticalStrokeColor = FColor.FromHex(damageTextConfig.CritStrokeColor);
		TextUiType = damageTextConfig.TextUiType;
	}

	public int GetConfigId()
	{
		return ConfigId;
	}

	public float GetRandomOffsetX()
	{
		return MathUtils.Instance.GetRandomFloatNumber(MinRandomOffsetX, MaxRandomOffsetX);
	}

	public float GetRandomOffsetY()
	{
		return MathUtils.Instance.GetRandomFloatNumber(MinRandomOffsetY, MaxRandomOffsetY);
	}

	public Nullable GetTextColor()
	{
		return TextColor;
	}

	public Nullable GetCriticalTextColor()
	{
		return CriticalTextColor;
	}

	public Nullable GetStrokeColor()
	{
		return StrokeColor;
	}

	public Nullable GetCriticalStrokeColor()
	{
		return CriticalStrokeColor;
	}

	public string GetCriticalNiagaraPath()
	{
		return CriticalNiagaraPath;
	}

	public string GetSequencePath(bool bOwnPlayerDamage, bool bCritical, bool bCustomText)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		DamageText value;
		if (bCustomText)
		{
			value = DamageTextConfig.Value;
			return value.DamageTextSequence;
		}
		if (bOwnPlayerDamage)
		{
			if (bCritical)
			{
				value = DamageTextConfig.Value;
				return value.OwnCriticalDamageSequence;
			}
			value = DamageTextConfig.Value;
			return value.OwnDamageSequence;
		}
		if (bCritical)
		{
			value = DamageTextConfig.Value;
			return value.MonsterCriticalDamageSequence;
		}
		value = DamageTextConfig.Value;
		return value.MonsterDamageSequence;
	}
}
