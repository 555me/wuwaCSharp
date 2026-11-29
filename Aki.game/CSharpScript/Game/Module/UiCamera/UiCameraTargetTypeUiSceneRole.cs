using System;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraTargetTypeUiSceneRole : UiCameraTargetType
{
	public UiCameraTargetTypeUiSceneRole()
		: base(EUiCameraAnimationTargetType.UiSceneRole)
	{
	}

	protected override AActor? GetTargetActor(SUiCameraAnimationSettings settings)
	{
		return (AActor?)(object)UiSceneManager.Instance.GetRoleSystemRoleActor();
	}

	protected override USkeletalMeshComponent? GetTargetSkeletalMesh(SUiCameraAnimationSettings settings)
	{
		return UiSceneManager.Instance.GetRoleSystemRoleActor()?.Model?.CheckGetComponent<UiModelActorComponent>()?.MainMeshComponent;
	}

	protected override string? GetTargetBodyKey()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		TsUiSceneRoleActor roleSystemRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
		IUiMorphData uiMorphData = roleSystemRoleActor?.Model?.GetComponent<UiRoleMorphComponent>()?.GetCurrentMorphData();
		if (uiMorphData != null)
		{
			return uiMorphData.RoleBody;
		}
		UiRoleDataComponent uiRoleDataComponent = roleSystemRoleActor?.Model?.CheckGetComponent<UiRoleDataComponent>();
		if (uiRoleDataComponent == null)
		{
			return null;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(uiRoleDataComponent.RoleConfigId);
		if (!roleConfig.HasValue)
		{
			return null;
		}
		if (uiRoleDataComponent.RoleSkinId <= 0)
		{
			RoleInfo value = roleConfig.Value;
			return value.RoleBody;
		}
		return RoleSkinModel.Instance.GetRoleSkinData(uiRoleDataComponent.RoleSkinId)?.GetRoleBody();
	}
}
