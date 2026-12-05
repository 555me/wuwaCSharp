using System;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraTargetTypePlayer : UiCameraTargetType
{
	public UiCameraTargetTypePlayer()
		: base(EUiCameraAnimationTargetType.Player)
	{
	}

	protected override AActor? GetTargetActor(SUiCameraAnimationSettings settings)
	{
		return CharacterController.Instance.GetActor(SceneTeamModel.Instance.GetCurrentEntity);
	}

	protected override USkeletalMeshComponent? GetTargetSkeletalMesh(SUiCameraAnimationSettings settings)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		AActor? actor = CharacterController.Instance.GetActor(SceneTeamModel.Instance.GetCurrentEntity);
		UActorComponent obj = ((actor != null) ? actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass())) : null);
		return (USkeletalMeshComponent?)(object)((obj is USkeletalMeshComponent) ? obj : null);
	}

	protected override string? GetTargetBodyKey()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (CheckInMotorcycle())
		{
			return "Motor";
		}
		SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		if (getCurrentTeamItem == null)
		{
			return null;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(getCurrentTeamItem.GetConfigId);
		if (!roleConfig.HasValue)
		{
			return null;
		}
		RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
		return valueOrDefault.RoleBody;
	}

	private static bool CheckInMotorcycle()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		CharacterActorComponent? characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		CharacterDriveVehicleComponent characterDriveVehicleComponent = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.CheckGetComponent<CharacterDriveVehicleComponent>() : null);
		Entity val = characterDriveVehicleComponent?.VehicleEntity;
		if (val != null && ((ObjectBase)val).Valid)
		{
			return (int)characterDriveVehicleComponent.VehicleType.GetValueOrDefault() == 5;
		}
		return false;
	}
}
