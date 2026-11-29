using Aki.Config;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class UiRoleHuluComponent : UiModelComponentBase, IUiModelVisible, IUiModelSetDitherEffect
{
	private UiModelDataComponent? ModelDataComponent;

	private UiRoleDataComponent? RoleDataComponent;

	private UiModelActorComponent? ActorComponent;

	private UiModelAnsControllerComponent? AnsControllerComponent;

	private SkeletalObserverHandle? HuluHandle;

	private FName SocketName = CharacterNameDefines.Instance.HULU_SOCKET_NAME;

	private EHuluState CurState;

	private bool? AwaitVisible;

	protected override void OnInit()
	{
		RoleDataComponent = Owner.CheckGetComponent<UiRoleDataComponent>();
		ModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
		ActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		AnsControllerComponent = Owner.CheckGetComponent<UiModelAnsControllerComponent>();
		HuluHandle = SkeletalObserverManager.NewSkeletalObserver(EUiModelUseWay.HuluOnRole);
		SetActive(isActive: false);
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnRoleMeshLoadComplete);
		EventSystem.Instance.AddWithTarget(Owner, EEventName.BeforeUiModelLoadStart, OnUiRoleModelStartLoad);
		AnsControllerComponent?.RegisterAnsTrigger(typeof(UiCalabashAnsContext), OnAnsBegin, OnAnsEnd);
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnRoleMeshLoadComplete);
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.BeforeUiModelLoadStart, OnUiRoleModelStartLoad);
		SkeletalObserverManager.DestroySkeletalObserver(HuluHandle);
	}

	public SkeletalObserverHandle GetHuluHandle()
	{
		return HuluHandle;
	}

	public void OnModelVisibleChange(bool visible)
	{
		if (!visible && CurState == EHuluState.Showing)
		{
			SetActive(isActive: false);
		}
		AwaitVisible = visible;
	}

	private void OnUiRoleModelStartLoad()
	{
		Refresh();
	}

	public void OnModelDitherEffectChange(float value)
	{
		HuluHandle?.Model?.CheckGetComponent<UiModelDataComponent>()?.SetDitherEffect(value);
	}

	public void Refresh()
	{
		UiModelBase model = HuluHandle.Model;
		UiHuluSkinDataComponent? uiHuluSkinDataComponent = model.CheckGetComponent<UiHuluSkinDataComponent>();
		uiHuluSkinDataComponent?.RefreshCurrentSkinData(RoleDataComponent.RoleConfigId);
		int modelId = uiHuluSkinDataComponent.ModelId;
		if (modelId != model.CheckGetComponent<UiModelDataComponent>()?.ModelConfigId)
		{
			model.CheckGetComponent<UiModelLoadComponent>()?.LoadModelByModelId(modelId);
		}
	}

	public void SetActive(bool isActive)
	{
		if ((!isActive || CurState != EHuluState.Showing) && (isActive || CurState != EHuluState.Hidden))
		{
			(HuluHandle?.Model?.CheckGetComponent<UiModelDataComponent>())?.SetVisible(isActive);
			CurState = ((!isActive) ? EHuluState.Hidden : EHuluState.Showing);
		}
	}

	public void StartHuluRotate()
	{
		if (HuluHandle != null)
		{
			int? intConfig = ConfigCommonParamById.GetIntConfig("hulu_rotate_time");
			UiModelRotateComponent? uiModelRotateComponent = HuluHandle?.Model?.CheckGetComponent<UiModelRotateComponent>();
			uiModelRotateComponent?.SetRotateParam(intConfig.Value, ERotateAxis.Roll, isPlus: false);
			uiModelRotateComponent?.StartRotate();
		}
	}

	public void AttachHuluToRole(FName socketName = default(FName))
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (socketName == default(FName))
		{
			socketName = CharacterNameDefines.Instance.HULU_CASE;
		}
		SocketName = socketName;
		ExecuteAttachHuluToRole();
	}

	private void ExecuteAttachHuluToRole()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		if (ModelDataComponent.GetModelLoadState() != EUiModelLoadState.LoadComplete)
		{
			return;
		}
		USkeletalMeshComponent mainMeshComponent = ActorComponent.MainMeshComponent;
		UiModelActorComponent? uiModelActorComponent = HuluHandle?.Model?.CheckGetComponent<UiModelActorComponent>();
		if (uiModelActorComponent != null)
		{
			AActor? actor = uiModelActorComponent.Actor;
			if (actor != null)
			{
				actor.K2_AttachToComponent((USceneComponent)(object)mainMeshComponent, SocketName, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
			}
		}
		FHitResult val = new FHitResult();
		if (uiModelActorComponent != null)
		{
			AActor? actor2 = uiModelActorComponent.Actor;
			if (actor2 != null)
			{
				actor2.D_K2_SetActorRelativeTransform(ref MathUtils.Instance.DefaultTransformDouble, false, ref val, false);
			}
		}
	}

	public void OnRoleMeshLoadComplete()
	{
		ExecuteAttachHuluToRole();
	}

	public void OnAnsBegin(UiAnsContextBase ansContext)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		UiCalabashAnsContext obj = ansContext as UiCalabashAnsContext;
		bool active = AwaitVisible ?? true;
		SetActive(active);
		AwaitVisible = null;
		if (obj.IsRotate)
		{
			StartHuluRotate();
		}
		FName socket = obj.Socket;
		AttachHuluToRole(socket);
	}

	public void OnAnsEnd(UiAnsContextBase ansContext)
	{
		(HuluHandle?.Model?.CheckGetComponent<UiModelRotateComponent>())?.StopRotate();
		SetActive(isActive: false);
	}

	public UiRoleHuluComponent()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
	}
}
