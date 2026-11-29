using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraTargetTypeUiSceneActor : UiCameraTargetType
{
	public UiCameraTargetTypeUiSceneActor()
		: base(EUiCameraAnimationTargetType.UiSceneActor)
	{
	}

	protected override AActor? GetTargetActor(SUiCameraAnimationSettings settings)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if ((int)UKuroUiSceneSystem.GetKuroUiSceneSystem(GlobalData.World).GetAllUiSceneLoadingState() != 3)
		{
			return null;
		}
		return UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName(settings.TargetActorTag).Value, (ECollectActorType)1);
	}

	protected override USkeletalMeshComponent? GetTargetSkeletalMesh(SUiCameraAnimationSettings settings)
	{
		return null;
	}

	protected override string? GetTargetBodyKey()
	{
		return null;
	}
}
