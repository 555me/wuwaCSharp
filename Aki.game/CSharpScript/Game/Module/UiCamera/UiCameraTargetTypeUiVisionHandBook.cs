using AkiClient.Game.Aki.Character.Kpose.Blueprint;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraTargetTypeUiVisionHandBook : UiCameraTargetType
{
	public UiCameraTargetTypeUiVisionHandBook()
		: base(EUiCameraAnimationTargetType.UiVisionHandBook)
	{
	}

	protected override AActor? GetTargetActor(SUiCameraAnimationSettings settings)
	{
		if (!GlobalData.IsUiSceneOpen)
		{
			return null;
		}
		return UiSceneManager.Instance.GetHandBookCaseActor();
	}

	protected override USkeletalMeshComponent? GetTargetSkeletalMesh(SUiCameraAnimationSettings settings)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		BP_KposeBase_C? handBookVision = UiSceneManager.Instance.GetHandBookVision();
		UActorComponent obj = ((handBookVision != null) ? ((AActor)handBookVision).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass())) : null);
		return (USkeletalMeshComponent?)(object)((obj is USkeletalMeshComponent) ? obj : null);
	}

	protected override string? GetTargetBodyKey()
	{
		return null;
	}
}
