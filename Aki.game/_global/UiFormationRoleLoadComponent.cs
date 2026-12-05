using System;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common;
using CSharpScript.Game.Module.Skin;
using UnrealEngine;

public class UiFormationRoleLoadComponent : UiModelLoadComponent
{
	private UiFormationRoleDataComponent? UiFormationRoleDataComponent;

	private UiRoleDataComponent? UiRoleDataComponent;

	protected override void OnInit()
	{
		base.OnInit();
		UiRoleDataComponent = Owner.CheckGetComponent<UiRoleDataComponent>();
		UiFormationRoleDataComponent = Owner.CheckGetComponent<UiFormationRoleDataComponent>();
	}

	protected override void OnEnd()
	{
		base.OnEnd();
	}

	public void LoadModelByRoleDataId(int roleDataId, int roleSkinId, bool waitMeshStreaming = false, Action? loadFinishCallBack = null)
	{
		if (roleDataId == UiRoleDataComponent.RoleDataId && roleSkinId == UiRoleDataComponent?.RoleSkinId)
		{
			SetTeamRolePosition();
			loadFinishCallBack?.Invoke();
		}
		else if (RoleModel.Instance?.GetRoleDataById(roleDataId) == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)108, "LoadModelByRoleDataId 本机 RoleModel 查不到该角色,队友角色应走 LoadModelByRoleConfigId", new ReadOnlySpan<(string, object)>(("roleDataId", (object)roleDataId)));
			loadFinishCallBack?.Invoke();
		}
		else
		{
			UiRoleDataComponent.SetRoleDataId(roleDataId, roleSkinId);
			LoadFinishCallBack = loadFinishCallBack;
			LoadModel(waitMeshStreaming);
		}
	}

	public void LoadModelByRoleConfigId(int roleConfigId, int skinId, bool waitMeshStreaming = false, Action? loadFinishCallBack = null)
	{
		int num = ((skinId <= 0 || RoleSkinModel.Instance.GetRoleSkinData(skinId) != null) ? skinId : 0);
		if (roleConfigId == UiRoleDataComponent.RoleConfigId && num == UiRoleDataComponent?.RoleSkinId)
		{
			SetTeamRolePosition();
			loadFinishCallBack?.Invoke();
		}
		else
		{
			UiRoleDataComponent.SetRoleConfigId(roleConfigId, num);
			LoadFinishCallBack = loadFinishCallBack;
			LoadModel(waitMeshStreaming);
		}
	}

	protected override string GetAnimClassPath()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin value = SkinConfig.Instance.GetRoleSkinConfig(UiRoleDataComponent.RoleSkinId).Value;
		return value.UiTeamABP;
	}

	protected override void FinishLoad()
	{
		SetTeamRolePosition();
		base.FinishLoad();
	}

	private void SetTeamRolePosition()
	{
		USkeletalMeshComponent val = UiModelActorComponent?.MainMeshComponent;
		if (val != null)
		{
			GetTeamRoleAnimInstance(val)?.SetPosition(UiFormationRoleDataComponent.Position);
		}
	}

	private ABP_TeamRole_Base_C? GetTeamRoleAnimInstance(USkeletalMeshComponent meshComponent)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		UAnimInstance linkedAnimGraphInstanceByTag = meshComponent.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_BASE);
		if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)linkedAnimGraphInstanceByTag, CharacterNameDefines.Instance.ABP_TEAM_ROLE_BASE))
		{
			return linkedAnimGraphInstanceByTag as ABP_TeamRole_Base_C;
		}
		UAnimInstance animInstance = meshComponent.GetAnimInstance();
		if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)animInstance, CharacterNameDefines.Instance.ABP_TEAM_ROLE_BASE))
		{
			return animInstance as ABP_TeamRole_Base_C;
		}
		UAnimInstance val = linkedAnimGraphInstanceByTag ?? animInstance;
		if (val != null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)108, "编队角色动画蓝图不是ABP_TeamRole_Base_C或其子类", new ReadOnlySpan<(string, object)>(("AnimInstance", (object)((UnrealUObject)val).GetName())));
		}
		return null;
	}
}
