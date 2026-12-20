using System;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class UiMotorRoleComponent : UiModelComponentBase, IUiModelVisible
{
	private TsUiSceneRoleActor? RoleActor;

	private UiRoleDataComponent? RoleDataComponent;

	private UiModelDataComponent? ModelDataComponent;

	private readonly FName SocketName = new FName("SeatProp01");

	private int AnimHandleId = UiModelResourcesManager.Instance.InvalidValue;

	private EMotorShowState CurState;

	protected override void OnInit()
	{
		RoleActor = UiSceneRoleActorManager.Instance.CreateUiSceneRoleActor(EUiModelUseWay.RoleOnMotor);
		RoleDataComponent = RoleActor.Model.CheckGetComponent<UiRoleDataComponent>();
		ModelDataComponent = RoleActor.Model.CheckGetComponent<UiModelDataComponent>();
		SetActive(isActive: false);
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnMotorMeshLoadComplete);
		EventSystem.Instance.AddWithTarget(Owner, EEventName.BeforeUiModelLoadStart, OnMotorModelStartLoad);
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnMotorMeshLoadComplete);
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.BeforeUiModelLoadStart, OnMotorModelStartLoad);
		CancelAnimLoad();
		if (RoleActor != null)
		{
			UiSceneRoleActorManager.Instance.DestroyUiSceneRoleActor(RoleActor.GetRoleActorIndex());
			RoleActor = null;
		}
	}

	public void OnModelVisibleChange(bool visible)
	{
		if (ModelDataComponent.GetModelLoadState() != EUiModelLoadState.LoadComplete)
		{
			SetActive(isActive: false);
		}
		else
		{
			SetActive(visible);
		}
	}

	private void OnMotorModelStartLoad()
	{
		Refresh();
	}

	public void Refresh()
	{
		TsUiSceneRoleActor roleActor = RoleActor;
		UiModelBase model = roleActor?.Model;
		if (model == null)
		{
			return;
		}
		UiMotorDataComponent motorDataComponent = Owner.CheckGetComponent<UiMotorDataComponent>();
		string animPath = motorDataComponent.GetAnimPath();
		if (string.IsNullOrEmpty(animPath))
		{
			return;
		}
		UiRoleLoadComponent loadComponent = model.CheckGetComponent<UiRoleLoadComponent>();
		CancelAnimLoad();
		LoadAnimByAnimPath(animPath, (UAnimationAsset animAsset) =>
		{
			if (RoleActor == roleActor && roleActor.Model == model)
			{
				int roleId = motorDataComponent.GetRoleId();
				int roleSkinId = motorDataComponent.GetRoleSkinId();
				if (roleId != RoleDataComponent.RoleConfigId || roleSkinId != RoleDataComponent.RoleSkinId)
				{
					SetActive(isActive: false);
					loadComponent.LoadModelByRoleConfigId(roleId, roleSkinId, waitMeshStreaming: true, () =>
					{
						//IL_0088: Unknown result type (might be due to invalid IL or missing references)
						//IL_008e: Expected Obj, but got Unknown
						//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
						if (RoleActor == roleActor && roleActor.Model == model)
						{
							UiModelDataComponent uiModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
							UiModelActorComponent uiModelActorComponent = RoleActor?.Model?.CheckGetComponent<UiModelActorComponent>();
							if (uiModelActorComponent?.Actor != null)
							{
								FHitResult val = new FHitResult();
								SModelConfig modelConfig = ModelUtil.GetModelConfig(uiModelDataComponent.ModelConfigId);
								uiModelActorComponent.Actor.D_K2_SetActorRelativeLocation(modelConfig.骑摩托位置偏移, false, ref val, false);
							}
							bool active = uiModelDataComponent != null && uiModelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete;
							SetActive(active);
							(RoleActor?.Model?.CheckGetComponent<UiModelAnimationComponent>())?.PlayAnimation(animAsset);
						}
					});
				}
			}
		});
	}

	public void SetActive(bool isActive)
	{
		UiModelDataComponent uiModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
		UiModelDataComponent uiModelDataComponent2 = RoleActor?.Model?.CheckGetComponent<UiModelDataComponent>();
		isActive &= uiModelDataComponent?.GetVisible() ?? false;
		if ((!isActive || CurState != EMotorShowState.Showing) && (isActive || CurState != EMotorShowState.Hidden))
		{
			uiModelDataComponent2?.SetVisible(isActive);
			CurState = ((!isActive) ? EMotorShowState.Hidden : EMotorShowState.Showing);
		}
	}

	public void OnMotorMeshLoadComplete()
	{
		ExecuteAttachRoleToMotor();
		SetActive(ModelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete);
	}

	private void ExecuteAttachRoleToMotor()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		UiModelActorComponent uiModelActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		if (Owner.CheckGetComponent<UiModelDataComponent>().GetModelLoadState() != EUiModelLoadState.LoadComplete)
		{
			return;
		}
		USkeletalMeshComponent mainMeshComponent = uiModelActorComponent.MainMeshComponent;
		UiModelActorComponent uiModelActorComponent2 = RoleActor?.Model?.CheckGetComponent<UiModelActorComponent>();
		if (uiModelActorComponent2 != null)
		{
			AActor? actor = uiModelActorComponent2.Actor;
			if (actor != null)
			{
				actor.K2_AttachToComponent((USceneComponent)(object)mainMeshComponent, SocketName, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)1, false, true);
			}
		}
		if (uiModelActorComponent2?.Actor != null)
		{
			FRotator val = new FRotator(0f, -90f, 0f);
			FHitResult val2 = new FHitResult();
			uiModelActorComponent2.Actor.K2_AddActorWorldRotation(val, false, ref val2, false);
			SModelConfig modelConfig = ModelUtil.GetModelConfig(Owner.CheckGetComponent<UiModelDataComponent>().ModelConfigId);
			uiModelActorComponent2.Actor.D_K2_SetActorRelativeLocation(modelConfig.骑摩托位置偏移, false, ref val2, false);
		}
	}

	private void LoadAnimByAnimPath(string standAnim, Action<UAnimationAsset> finishCallBack)
	{
		AnimHandleId = ResourceSystem.Instance.LoadAsync<UAnimationAsset>(standAnim, (Action<UAnimationAsset, string>)((UAnimationAsset? asset, string _) =>
		{
			if (asset == null)
			{
				Log.Instance.Error((ELogModule)36, (ELogAuthor)59, "UiMotorRoleComponent LoadAnimByAnimPath animAsset is null", new ReadOnlySpan<(string, object)>(("standAnim", (object)standAnim)));
			}
			else
			{
				finishCallBack(asset);
			}
		}), 100, "Ui.UiSceneModel");
	}

	private void CancelAnimLoad()
	{
		if (AnimHandleId != UiModelResourcesManager.Instance.InvalidValue)
		{
			ResourceSystem.Instance.CancelAsyncLoad(AnimHandleId);
			AnimHandleId = UiModelResourcesManager.Instance.InvalidValue;
		}
	}

	public UiMotorRoleComponent()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
	}
}
