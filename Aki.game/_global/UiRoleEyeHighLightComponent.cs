using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class UiRoleEyeHighLightComponent : UiModelComponentBase
{
	private UiModelActorComponent? ActorComponent;

	protected override void OnInit()
	{
		ActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnRoleMeshLoadComplete);
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnRoleMeshLoadComplete);
	}

	public void OnRoleMeshLoadComplete()
	{
		DisableEyeHighLight();
	}

	public void DisableEyeHighLight()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		FName[] slotNameList = new FName[2]
		{
			new FName("MI_Eyes"),
			new FName("MI_Eye")
		};
		FName lightDisableSwitch = new FName("LightDisableSwitch");
		USkeletalMeshComponent mainMeshComponent = ActorComponent.MainMeshComponent;
		DisableEyeHighLightByMeshComp(mainMeshComponent, slotNameList, lightDisableSwitch);
	}

	private void DisableEyeHighLightByMeshComp(USkeletalMeshComponent skeletalMeshComp, FName[] slotNameList, FName lightDisableSwitch)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		foreach (FName val in slotNameList)
		{
			int materialIndex = ((UMeshComponent)skeletalMeshComp).GetMaterialIndex(val);
			if (materialIndex >= 0)
			{
				UMaterialInterface material = ((UPrimitiveComponent)skeletalMeshComp).GetMaterial(materialIndex);
				UMaterialInstanceDynamic val2 = ((UPrimitiveComponent)skeletalMeshComp).CreateDynamicMaterialInstance(materialIndex, material, default(FName));
				if (val2 != null)
				{
					val2.SetScalarParameterValue(lightDisableSwitch, 0f);
				}
			}
		}
	}
}
