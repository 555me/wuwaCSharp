using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common;
using CSharpScript.Game.Module.Skin;
using UnrealEngine;

public class UiFormationRoleLoadComponent : UiModelLoadComponent
{
	private UiFormationRoleDataComponent? UiFormationRoleDataComponent;

	private UiRoleDataComponent? UiRoleDataComponent;

	private UiModelResourcePreload? IndependentEffectResources;

	private bool OptimizationEnabledForView;

	public bool UseMipRequest { get; set; }

	public bool IsFormation3DViewActive { get; private set; }

	public bool IsFormation3DOptimizationActive
	{
		get
		{
			if (IsFormation3DViewActive && Owner.UseWay == EUiModelUseWay.RoleInFormation)
			{
				return OptimizationEnabledForView;
			}
			return false;
		}
	}

	public bool UseFormation3DMipRequest
	{
		get
		{
			if (IsFormation3DOptimizationActive)
			{
				return UseMipRequest;
			}
			return false;
		}
	}

	protected override bool UseStreamingLoadStrategy => IsFormation3DOptimizationActive;

	protected override bool UseParallelResourceLoading
	{
		get
		{
			if (IsFormation3DOptimizationActive)
			{
				return Formation3DLoadSettings.IsParallelResourceLoadingEnabled();
			}
			return false;
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		UiRoleDataComponent = Owner.CheckGetComponent<UiRoleDataComponent>();
		UiFormationRoleDataComponent = Owner.CheckGetComponent<UiFormationRoleDataComponent>();
	}

	protected override void OnEnd()
	{
		SetFormation3DViewActive(active: false);
		base.OnEnd();
	}

	public void LoadModelByRoleDataId(int roleDataId, int roleSkinId, bool waitMeshStreaming = false, Action? loadFinishCallBack = null, int? meshStreamingTimeoutMs = null)
	{
		bool flag = roleDataId == UiRoleDataComponent.RoleDataId && roleSkinId == UiRoleDataComponent?.RoleSkinId;
		bool flag2;
		if (flag)
		{
			EUiModelLoadState? eUiModelLoadState = UiModelDataComponent?.GetModelLoadState();
			if (eUiModelLoadState.HasValue)
			{
				EUiModelLoadState valueOrDefault = eUiModelLoadState.GetValueOrDefault();
				if ((uint)(valueOrDefault - 1) <= 1u)
				{
					flag2 = true;
					goto IL_008a;
				}
			}
			flag2 = false;
			goto IL_008a;
		}
		goto IL_008d;
		IL_008d:
		if (flag)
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
			LoadModel(waitMeshStreaming, null, 0, meshStreamingTimeoutMs);
		}
		return;
		IL_008a:
		flag = flag2;
		goto IL_008d;
	}

	public void LoadModelByRoleConfigId(int roleConfigId, int skinId, bool waitMeshStreaming = false, Action? loadFinishCallBack = null, int? meshStreamingTimeoutMs = null)
	{
		int num = ((skinId <= 0 || RoleSkinModel.Instance.GetRoleSkinData(skinId) != null) ? skinId : 0);
		bool flag = roleConfigId == UiRoleDataComponent.RoleConfigId && num == UiRoleDataComponent?.RoleSkinId;
		bool flag2;
		if (flag)
		{
			EUiModelLoadState? eUiModelLoadState = UiModelDataComponent?.GetModelLoadState();
			if (eUiModelLoadState.HasValue)
			{
				EUiModelLoadState valueOrDefault = eUiModelLoadState.GetValueOrDefault();
				if ((uint)(valueOrDefault - 1) <= 1u)
				{
					flag2 = true;
					goto IL_00a0;
				}
			}
			flag2 = false;
			goto IL_00a0;
		}
		goto IL_00a3;
		IL_00a3:
		if (flag)
		{
			SetTeamRolePosition();
			loadFinishCallBack?.Invoke();
		}
		else
		{
			UiRoleDataComponent.SetRoleConfigId(roleConfigId, num);
			LoadFinishCallBack = loadFinishCallBack;
			LoadModel(waitMeshStreaming, null, 0, meshStreamingTimeoutMs);
		}
		return;
		IL_00a0:
		flag = flag2;
		goto IL_00a3;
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

	public void SetFormation3DViewActive(bool active)
	{
		if (IsFormation3DViewActive == active)
		{
			return;
		}
		bool isFormation3DOptimizationActive = IsFormation3DOptimizationActive;
		IsFormation3DViewActive = active;
		OptimizationEnabledForView = active && Formation3DLoadSettings.IsOptimizationEnabled();
		if (!active)
		{
			UseMipRequest = false;
			if (isFormation3DOptimizationActive)
			{
				CancelLoad();
				Owner.CheckGetComponent<UiModelEffectComponent>()?.DestroyAllEffect();
				Owner.CheckGetComponent<UiRoleWeaponComponent>()?.ClearFormation3DPreparation();
				Owner.CheckGetComponent<UiRoleOrnamentComponent>()?.ClearFormation3DPreparation();
			}
		}
	}

	protected override void OnMeshReadyForStreamingPrediction(int loadRequestId, TArray<USkeletalMesh> bundleMeshes)
	{
		if (UseFormation3DMipRequest)
		{
			SetTeamRolePosition();
			USkeletalMeshComponent val = UiModelActorComponent?.MainMeshComponent;
			if (val != null)
			{
				((USkinnedMeshComponent)val).SetMaxLOD(1);
				((USkinnedMeshComponent)val).SetOverrideMaxlod(true);
				((USkinnedMeshComponent)val).SetEnableMaxLod(true);
				((USkinnedMeshComponent)val).SetForcedLOD(0);
			}
		}
	}

	protected override void ConfigureMeshStreamTask(MeshStreamTaskContext context, int loadRequestId)
	{
		context.IsFormation3DRequest = IsFormation3DOptimizationActive;
		if (UseFormation3DMipRequest && UiModelActorComponent != null)
		{
			MarkStreamingStrategyRequest();
			Formation3DInitialEffectPreparation formation3DInitialEffectPreparation = new Formation3DInitialEffectPreparation(UiModelActorComponent, Owner.CheckGetComponent<UiModelEffectComponent>(), Owner.CheckGetComponent<UiModelAnsControllerComponent>());
			context.ReleaseFinishCondition = formation3DInitialEffectPreparation.Cancel;
			Formation3DMipRequest formation3DMipRequest = new Formation3DMipRequest(UiModelActorComponent, context.SkeletalMeshes, $"Body LoadRequestId={loadRequestId} Position={UiFormationRoleDataComponent?.Position ?? 0} RoleDataId={UiRoleDataComponent?.RoleDataId ?? 0} RoleConfigId={UiRoleDataComponent?.RoleConfigId ?? 0} SkinId={UiRoleDataComponent?.RoleSkinId ?? 0}");
			context.PollMipRequest = formation3DMipRequest.Poll;
			context.ReleaseMipRequest = formation3DMipRequest.Release;
		}
	}

	protected override List<string>? GetEffectAssetByAssetClass(UClass? asset)
	{
		IndependentEffectResources?.Clear();
		IndependentEffectResources = null;
		if (!IsFormation3DOptimizationActive)
		{
			return base.GetEffectAssetByAssetClass(asset);
		}
		if (asset == null)
		{
			return null;
		}
		List<string> paths = Formation3DAnimationEffectResources.Collect(asset, null, GetReplaceEffectMap());
		IndependentEffectResources = new UiModelResourcePreload(102);
		IndependentEffectResources.Add(paths);
		IndependentEffectResources.LoadAll();
		return null;
	}

	public override void CancelLoad()
	{
		IndependentEffectResources?.Clear();
		IndependentEffectResources = null;
		base.CancelLoad();
	}
}
