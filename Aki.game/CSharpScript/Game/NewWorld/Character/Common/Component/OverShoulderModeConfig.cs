using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Role.Common.Data.Structure;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class OverShoulderModeConfig
{
	public float MaxTurnSpeed;

	public float MinTurnSpeed;

	public float LerpBeginDeg;

	public float SprintExitDegAbs;

	public float LerpPow = 1f;

	public UCurveFloat? LerpCurve;

	public List<int> TagList = new List<int>();

	public void InitFromAsset(BP_OverShoulderModeConfig_C asset)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		MaxTurnSpeed = asset.MaxTurnSpeed;
		MinTurnSpeed = asset.MinTurnSpeed;
		LerpBeginDeg = asset.LerpBeginDeg;
		LerpPow = asset.LerpPow;
		LerpCurve = asset.LerpCurve;
		SprintExitDegAbs = asset.SprintExitInputDegAbs;
		for (int i = 0; i < asset.TagList.GameplayTags.Num(); i++)
		{
			TagList.Add(GameplayTagExtensions.TagId(asset.TagList.GameplayTags.Get(i)));
		}
	}

	public bool IsValid()
	{
		if (MinTurnSpeed <= MaxTurnSpeed && MinTurnSpeed > 0f)
		{
			return SprintExitDegAbs > 0f;
		}
		return false;
	}

	public void TryAddOrRemoveTags(Entity entity, bool isAdd = true)
	{
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return;
		}
		if (isAdd)
		{
			for (int i = 0; i < TagList.Count; i++)
			{
				component.AddTag(TagList[i]);
			}
		}
		else
		{
			for (int j = 0; j < TagList.Count; j++)
			{
				component.RemoveTag(TagList[j]);
			}
		}
	}

	public float GetLerpDegAlpha(float inAlpha)
	{
		float num = MathUtils.Instance.Clamp(inAlpha, 0f, 1f);
		UCurveFloat? lerpCurve = LerpCurve;
		if (lerpCurve != null && ((UnrealObject)lerpCurve).IsValid())
		{
			return MathUtils.Instance.Clamp(LerpCurve.GetFloatValue(num), 0f, 1f);
		}
		return MathF.Pow(num, LerpPow);
	}
}
