using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public abstract class UiCameraTargetType
{
	public EUiCameraAnimationTargetType TargetType { get; }

	public AActor? Actor { get; private set; }

	public USkeletalMeshComponent? SkeletalMesh { get; private set; }

	public string? BodyKey { get; private set; }

	protected UiCameraTargetType(EUiCameraAnimationTargetType targetType)
	{
		TargetType = targetType;
	}

	public void Refresh(SUiCameraAnimationSettings settings)
	{
		Actor = GetTargetActor(settings);
		SkeletalMesh = GetTargetSkeletalMesh(settings);
		BodyKey = GetTargetBodyKey();
	}

	public string? RefreshBodyKey()
	{
		BodyKey = GetTargetBodyKey();
		return BodyKey;
	}

	protected abstract AActor? GetTargetActor(SUiCameraAnimationSettings settings);

	protected abstract USkeletalMeshComponent? GetTargetSkeletalMesh(SUiCameraAnimationSettings settings);

	protected abstract string? GetTargetBodyKey();
}
