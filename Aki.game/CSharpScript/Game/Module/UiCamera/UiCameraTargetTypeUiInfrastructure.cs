using System;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using CSharpScript.Game.Module.Infrastructure;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraTargetTypeUiInfrastructure : UiCameraTargetType
{
	public UiCameraTargetTypeUiInfrastructure()
		: base(EUiCameraAnimationTargetType.UiInfrastructure)
	{
	}

	protected override AActor? GetTargetActor(SUiCameraAnimationSettings settings)
	{
		return null;
	}

	protected override USkeletalMeshComponent? GetTargetSkeletalMesh(SUiCameraAnimationSettings settings)
	{
		return null;
	}

	protected override string? GetTargetBodyKey()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable roadConfigById = InfrastructureConfig.Instance.GetRoadConfigById(InfrastructureModel.Instance.InteractingRoadId);
		if (!roadConfigById.HasValue)
		{
			return null;
		}
		InfrRoadBuild valueOrDefault = roadConfigById.GetValueOrDefault();
		return valueOrDefault.BodyCameraSettingsName;
	}
}
