using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraTargetTypeUiSceneSkeletal : UiCameraTargetType
{
	public UiCameraTargetTypeUiSceneSkeletal()
		: base(EUiCameraAnimationTargetType.UiSceneSkeletal)
	{
	}

	protected override AActor? GetTargetActor(SUiCameraAnimationSettings settings)
	{
		return GetActorComponent()?.Actor;
	}

	protected override USkeletalMeshComponent? GetTargetSkeletalMesh(SUiCameraAnimationSettings settings)
	{
		return GetActorComponent()?.MainMeshComponent;
	}

	protected override string? GetTargetBodyKey()
	{
		return null;
	}

	private static UiModelActorComponent? GetActorComponent()
	{
		return SkeletalObserverManager.GetLastSkeletalObserver()?.Model?.CheckGetComponent<UiModelActorComponent>();
	}
}
