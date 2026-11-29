using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraTargetTypeUiSceneHulu : UiCameraTargetType
{
	public UiCameraTargetTypeUiSceneHulu()
		: base(EUiCameraAnimationTargetType.UiSceneHulu)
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
		return UiSceneManager.Instance.GetHuluObserver()?.Model?.CheckGetComponent<UiModelActorComponent>();
	}
}
