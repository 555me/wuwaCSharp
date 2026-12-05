using System;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraTargetTypeUiSceneFormationRole : UiCameraTargetType
{
	public UiCameraTargetTypeUiSceneFormationRole()
		: base(EUiCameraAnimationTargetType.UiSceneFormationRole)
	{
	}

	protected override AActor? GetTargetActor(SUiCameraAnimationSettings settings)
	{
		return (AActor?)(object)UiSceneManager.Instance.GetCurrentSelectFormationRoleActor();
	}

	protected override USkeletalMeshComponent? GetTargetSkeletalMesh(SUiCameraAnimationSettings settings)
	{
		return UiSceneManager.Instance.GetCurrentSelectFormationRoleActor()?.Model?.CheckGetComponent<UiModelActorComponent>()?.MainMeshComponent;
	}

	protected override string? GetTargetBodyKey()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		UiRoleDataComponent uiRoleDataComponent = UiSceneManager.Instance.GetCurrentSelectFormationRoleActor()?.Model?.CheckGetComponent<UiRoleDataComponent>();
		if (uiRoleDataComponent == null)
		{
			return null;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(uiRoleDataComponent.RoleConfigId);
		if (!roleConfig.HasValue)
		{
			return null;
		}
		if (uiRoleDataComponent.RoleSkinId > 0)
		{
			return RoleSkinModel.Instance.GetRoleSkinData(uiRoleDataComponent.RoleSkinId)?.GetRoleBody();
		}
		RoleInfo value = roleConfig.Value;
		return value.RoleBody;
	}
}
