using UnrealEngine;

public class SkeletalMeshComponentPool : SceneComponentPool<USkeletalMeshComponent>
{
	protected override void ActiveComponent(USkeletalMeshComponent component)
	{
		((USceneComponent)component).SetHiddenInGame(false, false);
		((UActorComponent)component).SetComponentTickEnabled(true);
	}

	protected override void CleanComponent(USkeletalMeshComponent component)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		((USkinnedMeshComponent)component).SetSkeletalMesh((USkeletalMesh)null, true);
		component.SetAnimClass(default(UClassStackOnlyPtr));
		((USceneComponent)component).SetHiddenInGame(true, false);
		((UActorComponent)component).SetComponentTickEnabled(false);
	}

	protected override USkeletalMeshComponent? CreateComponent()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckPoolRange())
		{
			return null;
		}
		UActorComponent val = ActorInternal.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
		UActorComponent obj = ((val is USkeletalMeshComponent) ? val : null);
		MeshComponentUtils.RelativeAttachComponentOnSafe((USceneComponent)(object)obj, AttachComponentInternal);
		return (USkeletalMeshComponent?)(object)obj;
	}
}
