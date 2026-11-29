using AkiClient.Game.Aki.Data.Entity.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using CSharpScript.Game.Module.Interaction;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraTargetTypeNpc : UiCameraTargetType
{
	public UiCameraTargetTypeNpc()
		: base(EUiCameraAnimationTargetType.Npc)
	{
	}

	protected override AActor? GetTargetActor(SUiCameraAnimationSettings settings)
	{
		return InteractionModel.Instance.CurrentInteractUeActor;
	}

	protected override USkeletalMeshComponent? GetTargetSkeletalMesh(SUiCameraAnimationSettings settings)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		AActor currentInteractUeActor = InteractionModel.Instance.CurrentInteractUeActor;
		if (currentInteractUeActor == null || !((UnrealObject)currentInteractUeActor).IsValid())
		{
			return null;
		}
		UActorComponent componentByClass = currentInteractUeActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		return (USkeletalMeshComponent?)(object)((componentByClass is USkeletalMeshComponent) ? componentByClass : null);
	}

	protected override string? GetTargetBodyKey()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		int? currentInteractEntityId = InteractionModel.Instance.CurrentInteractEntityId;
		Entity obj = (currentInteractEntityId.HasValue ? EntitySystem.Instance.Get(currentInteractEntityId.Value) : null);
		CreatureDataComponent creatureDataComponent = ((obj != null) ? obj.GetComponent<CreatureDataComponent>() : null);
		if (creatureDataComponent == null)
		{
			return null;
		}
		return TEnumAsByte<EBodyType>.op_Implicit(creatureDataComponent.GetModelConfig().体型类型) switch
		{
			EBodyType.FemaleM => "FemaleM", 
			EBodyType.FemaleMS => "FemaleMS", 
			EBodyType.FemaleS => "FemaleS", 
			EBodyType.FemaleXL => "FemaleXL", 
			EBodyType.MaleM => "MaleM", 
			EBodyType.MaleS => "MaleS", 
			EBodyType.MaleXL => "MaleXL", 
			EBodyType.ShopHand => "ShopHand", 
			EBodyType.ShopStore => "ShopStore", 
			EBodyType.ShopDoll => "ShopDoll", 
			EBodyType.ShopPhonograph => "ShopPhonograph", 
			EBodyType.ShopPicture => "ShopPicture", 
			_ => null, 
		};
	}
}
