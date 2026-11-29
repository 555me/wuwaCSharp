using Aki.Config;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraTargetTypeSailDock : UiCameraTargetType
{
	public UiCameraTargetTypeSailDock()
		: base(EUiCameraAnimationTargetType.SailDock)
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
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		FishingPort fishingPortConfig = FishingConfig.Instance.GetFishingPortConfig(FishingModel.Instance.DockId);
		return (EFishingPort)fishingPortConfig.SailingPoint switch
		{
			EFishingPort.FishingShipOne => "FishingShipOne", 
			EFishingPort.FishingShipTwo => "FishingShipTwo", 
			EFishingPort.FishingShipThree => "FishingShipThree", 
			EFishingPort.FishingShipFour => "FishingShipFour", 
			_ => null, 
		};
	}
}
