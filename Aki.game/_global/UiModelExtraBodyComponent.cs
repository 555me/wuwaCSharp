using UnrealEngine;

public class UiModelExtraBodyComponent : UiModelComponentBase, IUiModelVisible
{
	public void OnModelVisibleChange(bool visible)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		AActor val = Owner.CheckGetComponent<UiModelActorComponent>()?.Actor;
		if (val == null)
		{
			return;
		}
		TArray<UActorComponent> val2 = val.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		for (int i = 0; i < val2.Num(); i++)
		{
			UActorComponent val3 = val2.Get(i);
			USkeletalMeshComponent val4 = (USkeletalMeshComponent)(object)((val3 is USkeletalMeshComponent) ? val3 : null);
			if (val4 != null && ((UnrealUObject)val4).GetName().EndsWith("_ExtraMesh"))
			{
				((USceneComponent)val4).SetHiddenInGame(!visible, false);
			}
		}
	}
}
