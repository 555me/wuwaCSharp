using System;
using AkiClient.Game.Aki.Data.Qte;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public abstract class CommonQteItemBase : UiPanelBase
{
	public abstract void SetQteContext(CommonQteContextBase context);

	public abstract void PlayQteStart();

	public abstract void OnInputTest();

	public virtual void SetPreloadQte(int qteId)
	{
	}

	public abstract void Reattach(CommonQteContextBase context);
}
public abstract class CommonQteItemBase<TContextType> : CommonQteItemBase where TContextType : CommonQteContextBase
{
	private const float SCALE_TOLERATION = 0.01f;

	protected bool IsMobile;

	protected bool IsQteActive;

	protected bool IsQtePlayStart;

	protected bool IsQteStart;

	protected bool IsQteEnd;

	protected bool IsQteInteractive;

	protected bool IsQtePause;

	protected bool HasBindAction;

	protected string QteAction = "";

	protected int QteHandle = -1;

	protected TContextType? CommonQteContext;

	protected bool IsBindEvents;

	protected TimerHandle? TickTimer;

	protected Number TickInterval = Number.op_Implicit(20);

	protected bool IsAttaching;

	protected bool IsKeepRelativeToCamera;

	protected bool IsUseTargetScreenPos;

	protected Rotator? OffsetRotator;

	protected Rotator? TempRotator;

	protected bool IsInitPositionRef;

	protected FVector2D ScreenPositionRef;

	protected int ViewportSizeX;

	protected int ViewportSizeY;

	protected Vector2D? UiRootSize;

	protected Vector2D? PointTransform;

	protected Vector2D? UiPositionOffset;

	protected AActor? AttachTarget;

	protected UUIItem? AttachRootItem;

	protected UCurveFloat? ScaleCurve;

	protected Vector? ScaleVector;

	protected Vector? TargetLocation;

	private int? WorldUiRootOriginalDepth;

	protected override void OnRegisterComponent()
	{
		IsMobile = Info.Instance.IsInTouch();
	}

	protected override void OnStart()
	{
		UUIItem floatUnit = UiLayer.Instance.GetFloatUnit(ELayerType.BattleFloat, 2);
		if (floatUnit != null)
		{
			GetOriginalItem().SetUIParent(floatUnit, false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		UnbindEvents();
		UnbindAction();
		if (!IsQteEnd)
		{
			TContextType? commonQteContext = CommonQteContext;
			if (commonQteContext != null && commonQteContext.IsActive())
			{
				CommonQteController.Instance.StopQte(CommonQteContext.HandleId);
			}
		}
		CommonQteContext = null;
		QteHandle = -1;
		QteAction = "";
		ClearTickTimer();
		if (WorldUiRootOriginalDepth.HasValue)
		{
			AActor? worldSpaceUiRoot = UiLayer.Instance.WorldSpaceUiRoot;
			UActorComponent obj = ((worldSpaceUiRoot != null) ? worldSpaceUiRoot.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIWorldSpaceInteraction.StaticClass())) : null);
			ULGUIWorldSpaceInteraction val = (ULGUIWorldSpaceInteraction)(object)((obj is ULGUIWorldSpaceInteraction) ? obj : null);
			if (val != null)
			{
				((ULGUIBaseRaycaster)val).depth = WorldUiRootOriginalDepth.Value;
			}
			WorldUiRootOriginalDepth = null;
		}
	}

	protected void BindAction()
	{
		if (HasBindAction)
		{
			return;
		}
		HasBindAction = true;
		if (!IsMobile && IsUseBaseAction() && !string.IsNullOrEmpty(QteAction))
		{
			InputDistributeController.Instance.BindActionIgnoreLimit(QteAction, OnInputCallback);
			if (QteAction == "幻象1")
			{
				InputDistributeController.Instance.BindActionIgnoreLimit("通用交互", OnInputInteract);
			}
		}
		OnBindAction();
	}

	protected void UnbindAction()
	{
		if (!HasBindAction)
		{
			return;
		}
		HasBindAction = false;
		if (!IsMobile && IsUseBaseAction() && !string.IsNullOrEmpty(QteAction))
		{
			InputDistributeController.Instance.UnBindActionIgnoreLimit(QteAction, OnInputCallback);
			if (QteAction == "幻象1")
			{
				InputDistributeController.Instance.UnBindActionIgnoreLimit("通用交互", OnInputInteract);
			}
		}
		OnUnbindAction();
	}

	protected virtual void OnBindAction()
	{
	}

	protected virtual void OnUnbindAction()
	{
	}

	protected virtual bool IsUseBaseAction()
	{
		return true;
	}

	protected void OnInputCallback(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (IsValidInput())
		{
			switch (actionType)
			{
			case InputDistributeDefine.EActionType.Press:
				OnInputPress();
				break;
			case InputDistributeDefine.EActionType.Release:
				OnInputRelease();
				break;
			}
		}
	}

	private void OnInputInteract(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (!Info.Instance.IsInGamepad())
		{
			return;
		}
		SkillButtonUiModel instance = SkillButtonUiModel.Instance;
		if (instance != null && instance.GamepadData?.SwitchInteractData.IsSwitchInteractOpen == true)
		{
			SkillButtonUiModel instance2 = SkillButtonUiModel.Instance;
			if (instance2 != null && instance2.GamepadData?.SwitchInteractData.State == EGamepadSwitchInteractState.Explore && QteAction == "幻象1")
			{
				OnInputCallback(QteAction, actionType, inputIdentification);
			}
		}
	}

	protected virtual void OnInputPress()
	{
	}

	protected virtual void OnInputRelease()
	{
	}

	public override void OnInputTest()
	{
		OnInputPress();
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		ResumeQte();
	}

	protected override void OnBeforeHide()
	{
		base.OnBeforeHide();
		PauseQte();
	}

	private void BindEvents()
	{
		if (!IsBindEvents)
		{
			IsBindEvents = true;
			EventSystem.Instance.Emit(EEventName.DisableCustomInputData, ((UnrealUObject)RootActor).GetName());
			BattleUiModel.Instance.ChildViewData.AddCallback(EBattleUiChild.PanelQTE, OnBattleUiVisibleChanged);
			EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)OnTriggerUiTimeDilation);
			EventSystem.Instance.Add<int?>(EEventName.CommonQteEnd, OnCommonQteEnd);
		}
	}

	private void UnbindEvents()
	{
		if (IsBindEvents)
		{
			IsBindEvents = false;
			EventSystem.Instance.Emit(EEventName.EnableCacheCustomInputData, ((UnrealUObject)RootActor).GetName());
			BattleUiModel.Instance.ChildViewData.RemoveCallback(EBattleUiChild.PanelQTE, OnBattleUiVisibleChanged);
			EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)OnTriggerUiTimeDilation);
			EventSystem.Instance.Remove<int?>(EEventName.CommonQteEnd, OnCommonQteEnd);
		}
	}

	private void OnCommonQteEnd(int? handleId)
	{
		if (QteHandle == handleId)
		{
			HandleQteEnd();
		}
	}

	private void OnBattleUiVisibleChanged()
	{
		if (CommonQteContext != null && !IsAttaching && CommonQteContext.Source == EQteSource.Battle)
		{
			bool childVisible = BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.PanelQTE);
			if (GetActive() != childVisible)
			{
				SetActive(childVisible);
			}
		}
	}

	private void OnTriggerUiTimeDilation()
	{
		if (!IsQteEnd && !CommonQteController.Instance.IsSelfTriggeringTimeDilationChange())
		{
			if (Time.Instance.TimeDilation == 0f)
			{
				PauseQte();
			}
			else
			{
				ResumeQte(delay: true);
			}
		}
	}

	protected void Tick(float delta)
	{
		if (IsKeepRelativeToCamera)
		{
			UpdateRelativeRotation();
		}
		else if (IsUseTargetScreenPos)
		{
			UpdateScreenPosition();
		}
		if (ScaleCurve != null)
		{
			UpdateScale();
		}
		OnTick(delta);
	}

	protected virtual void OnTick(float delta)
	{
		UUIItem? originalItem = GetOriginalItem();
		if (originalItem == null || !((UnrealObject)originalItem).IsValid())
		{
			if (CommonQteContext == null || CommonQteContext.IsInvalid())
			{
				HandleQteEnd();
			}
			else
			{
				CommonQteController.Instance.StopQte(CommonQteContext.HandleId);
			}
		}
		else
		{
			if (!IsQteStart || IsQteEnd || IsQtePause)
			{
				return;
			}
			if (CommonQteContext == null || CommonQteContext.IsInvalid())
			{
				HandleQteEnd();
				return;
			}
			CommonQteContext.UpdateTime(delta);
			if (CommonQteContext != null)
			{
				OnTickQteItem(delta);
			}
			CommonQteModel instance = CommonQteModel.Instance;
			if (instance != null && instance.IsRefreshMode)
			{
				RefreshUiOffset();
			}
		}
	}

	protected virtual void OnTickQteItem(float delta)
	{
	}

	protected void PauseQte()
	{
		if (!IsQtePause && !IsQteEnd)
		{
			TimerHandle? tickTimer = TickTimer;
			if (tickTimer != null)
			{
				tickTimer.Pause();
			}
			IsQtePause = true;
			if (IsQteActive)
			{
				OnQtePause();
			}
		}
	}

	protected void ResumeQte(bool delay = false)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		if (!IsQtePause || IsQteEnd)
		{
			return;
		}
		TimerHandle? tickTimer = TickTimer;
		if (tickTimer != null)
		{
			tickTimer.Resume();
		}
		IsQtePause = false;
		if (!IsQteActive)
		{
			return;
		}
		if (delay)
		{
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				UUIItem? originalItem = GetOriginalItem();
				if (originalItem != null && ((UnrealObject)originalItem).IsValid())
				{
					OnQteResume();
				}
			}), (Stat)null, (string)null);
		}
		else
		{
			OnQteResume();
		}
	}

	protected virtual void OnQtePause()
	{
		if (CommonQteContext != null)
		{
			CommonQteController.Instance.PauseQte(CommonQteContext.HandleId);
		}
		UnbindAction();
	}

	protected virtual void OnQteResume()
	{
		if (CommonQteContext != null)
		{
			CommonQteController.Instance.ResumeQte(CommonQteContext.HandleId);
		}
		if (IsQteActive)
		{
			BindAction();
		}
		if (!IsQtePlayStart)
		{
			PlayQteStart();
		}
	}

	protected void HandleQteEnd()
	{
		if (!IsQteEnd)
		{
			IsQteEnd = true;
			OnHandleQteEnd();
			UnbindAction();
			ClearTickTimer();
		}
	}

	protected virtual void OnHandleQteEnd()
	{
	}

	public bool IsValidInput()
	{
		if (!IsQteInteractive || IsQteEnd || IsQtePause)
		{
			return false;
		}
		return true;
	}

	public override void PlayQteStart()
	{
		Log.Instance.Info((ELogModule)197, (ELogAuthor)68, "[CommonQteItemBase] PlayQteStart", default(ReadOnlySpan<(string, object)>));
		if (IsQtePlayStart || !IsQteActive || IsQteEnd || IsQtePause || CommonQteContext == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("IsQtePlayStart", IsQtePlayStart);
			buffer[1] = ("IsQteActive", IsQteActive);
			buffer[2] = ("IsQteEnd", IsQteEnd);
			buffer[3] = ("IsQtePause", IsQtePause);
			buffer[4] = ("CommonQteContext", CommonQteContext != null);
			instance.Info((ELogModule)197, (ELogAuthor)68, "[CommonQteItemBase] PlayQteStart Failed", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			IsQtePlayStart = true;
			OnPlayQteStart();
			CommonQteController.Instance.SetExpiredTimer(CommonQteContext);
		}
	}

	protected virtual void OnPlayQteStart()
	{
	}

	public override void SetQteContext(CommonQteContextBase context)
	{
		if (IsContextMatched(context))
		{
			QteHandle = context.HandleId;
			CommonQteContext = (TContextType)context;
			string action = context.GetAction();
			if (!string.IsNullOrEmpty(action))
			{
				QteAction = action;
				OnRefreshActionUi(action);
			}
			IsQteInteractive = false;
			object uiConfig = context.GetUiConfig();
			if (uiConfig != null)
			{
				ApplyBaseUiConfig(uiConfig);
			}
			TryApplyQteUiConfig(uiConfig);
			TryApplyQteIcon(context);
			RefreshUiOffset();
			SetQteActive(context);
			PlayQteStart();
		}
	}

	private void ApplyBaseUiConfig(object uiConfig)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		bool isQteInteractive;
		if (uiConfig is SCommonQte_SingleClick sCommonQte_SingleClick)
		{
			isQteInteractive = sCommonQte_SingleClick.InteractiveTiming == TEnumAsByte<ECommonQteInteractiveTiming>.op_Implicit(ECommonQteInteractiveTiming.始终);
		}
		else if (uiConfig is SCommonQte_ContinuousClick sCommonQte_ContinuousClick)
		{
			isQteInteractive = sCommonQte_ContinuousClick.InteractiveTiming == TEnumAsByte<ECommonQteInteractiveTiming>.op_Implicit(ECommonQteInteractiveTiming.始终);
		}
		else
		{
			isQteInteractive = ((uiConfig is SCommonQte_LongPress sCommonQte_LongPress) ? (sCommonQte_LongPress.InteractiveTiming == TEnumAsByte<ECommonQteInteractiveTiming>.op_Implicit(ECommonQteInteractiveTiming.始终)) : (uiConfig is SCommonQte_Drag sCommonQte_Drag && sCommonQte_Drag.InteractiveTiming == TEnumAsByte<ECommonQteInteractiveTiming>.op_Implicit(ECommonQteInteractiveTiming.始终)));
		}
		IsQteInteractive = isQteInteractive;
	}

	protected virtual bool IsContextMatched(CommonQteContextBase context)
	{
		return context is TContextType;
	}

	protected virtual void OnRefreshActionUi(string action)
	{
	}

	protected virtual void TryApplyQteUiConfig(object? uiConfig)
	{
	}

	protected virtual void TryApplyQteIcon(CommonQteContextBase context)
	{
		ULGUITexturePackerSpriteData val = context.Resource?.Icon;
		if (val != null)
		{
			OnRefreshIcon(val);
		}
	}

	protected virtual void OnRefreshIcon(ULGUITexturePackerSpriteData sprite)
	{
	}

	protected void SetQteActive(CommonQteContextBase context)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		IsQteActive = true;
		ClearTickTimer();
		TickTimer = TimerSystem.Instance.Forever((TTimerAction)Tick, Number.op_Implicit(TickInterval), 1f, (Stat)null, (string)null, true);
		if (context.IsAttachToActor())
		{
			SCommonQte_Attach? attachConfig = context.GetAttachConfig();
			if (attachConfig.HasValue && attachConfig.GetValueOrDefault().UseTargetScreenPos)
			{
				AttachToTargetScreenPos(context);
			}
			else
			{
				AttachToTarget(context);
			}
			if (Time.Instance.TimeDilation == 0f)
			{
				PauseQte();
			}
		}
		else if (context.Source == EQteSource.CG)
		{
			UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.VideoView);
			if (viewByName != null)
			{
				UUIItem rootItem = viewByName.GetRootItem();
				if (rootItem != null)
				{
					GetOriginalItem().SetUIParent(rootItem, false);
				}
			}
		}
		else if (context.Source == EQteSource.Battle)
		{
			bool childVisible = BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.PanelQTE);
			if (GetActive() != childVisible)
			{
				SetActive(childVisible);
			}
			if (!childVisible || Time.Instance.TimeDilation == 0f)
			{
				PauseQte();
			}
		}
		else if (context.Source == EQteSource.Level && Time.Instance.TimeDilation == 0f)
		{
			PauseQte();
		}
		BindEvents();
		if (!IsQtePause)
		{
			BindAction();
		}
	}

	protected void AttachToTarget(CommonQteContextBase context)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte_Attach? attachConfig = context.GetAttachConfig();
		AActor attachTarget = context.GetAttachTarget();
		if (!attachConfig.HasValue || attachTarget == null)
		{
			return;
		}
		SCommonQte_Attach value = attachConfig.Value;
		OffsetRotator = Rotator.Create((float)value.Rotation.X, (float)value.Rotation.Y, (float)value.Rotation.Z);
		TempRotator = Rotator.Create();
		IsKeepRelativeToCamera = value.KeepRelativeToCamera;
		AttachTarget = attachTarget;
		UActorComponent componentByClass = attachTarget.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USceneComponent.StaticClass()));
		USceneComponent val = (USceneComponent)(object)((componentByClass is USceneComponent) ? componentByClass : null);
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((AActor)rootActor).K2_AttachToComponent(val, FName.op_Implicit((string)null), (EAttachmentRule)0, (EAttachmentRule)(IsKeepRelativeToCamera ? 1 : 0), (EAttachmentRule)0, false, true);
		}
		UpdateRelativeRotation();
		Vector val2 = Vector.Create(value.Location.X, value.Location.Y, value.Location.Z);
		FHitResult val3 = null;
		AUIBaseActor? rootActor2 = RootActor;
		if (rootActor2 != null)
		{
			((AActor)rootActor2).D_K2_SetActorRelativeLocation(val2.ToUeVector(false), false, ref val3, true);
		}
		ScaleCurve = context.Resource?.ScaleCurve;
		if (ScaleCurve != null)
		{
			TargetLocation = Vector.Create();
			ScaleVector = Vector.Create(1.0, 1.0, 1.0);
			UpdateScale();
		}
		IsAttaching = true;
		SetUiActive(visibility: true);
		if (context.Source == EQteSource.Plot)
		{
			AActor? uiRoot = UiLayer.Instance.UiRoot;
			UActorComponent obj = ((uiRoot != null) ? uiRoot.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIScreenSpaceInteraction.StaticClass())) : null);
			ULGUIScreenSpaceInteraction val4 = (ULGUIScreenSpaceInteraction)(object)((obj is ULGUIScreenSpaceInteraction) ? obj : null);
			AActor? worldSpaceUiRoot = UiLayer.Instance.WorldSpaceUiRoot;
			UActorComponent obj2 = ((worldSpaceUiRoot != null) ? worldSpaceUiRoot.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIWorldSpaceInteraction.StaticClass())) : null);
			ULGUIWorldSpaceInteraction val5 = (ULGUIWorldSpaceInteraction)(object)((obj2 is ULGUIWorldSpaceInteraction) ? obj2 : null);
			if (val4 != null && val5 != null)
			{
				WorldUiRootOriginalDepth = ((ULGUIBaseRaycaster)val5).depth;
				((ULGUIBaseRaycaster)val5).depth = ((ULGUIBaseRaycaster)val4).depth + 1;
			}
		}
	}

	private void UpdateRelativeRotation()
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		UUIItem attachRootItem = GetAttachRootItem();
		if (attachRootItem != null && TempRotator != null && OffsetRotator != null)
		{
			if (IsKeepRelativeToCamera)
			{
				Rotator cameraRotator = CameraController.Instance.MainModel.CameraRotator;
				float num = cameraRotator.Pitch - 90f;
				float num2 = cameraRotator.Yaw + 90f;
				TempRotator.Roll = OffsetRotator.Roll + num;
				TempRotator.Pitch = OffsetRotator.Pitch;
				TempRotator.Yaw = OffsetRotator.Yaw + num2;
				FRotator val = TempRotator.ToUeRotator();
				attachRootItem.SetUIWorldRotation(ref val);
			}
			else
			{
				TempRotator.Roll = OffsetRotator.Roll - 90f;
				TempRotator.Pitch = OffsetRotator.Pitch;
				TempRotator.Yaw = OffsetRotator.Yaw;
				FRotator val = TempRotator.ToUeRotator();
				attachRootItem.SetUIRelativeRotation(ref val);
			}
		}
	}

	protected void AttachToTargetScreenPos(CommonQteContextBase context)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte_Attach? attachConfig = context.GetAttachConfig();
		AActor attachTarget = context.GetAttachTarget();
		if (attachConfig.HasValue && attachTarget != null)
		{
			SCommonQte_Attach value = attachConfig.Value;
			IsUseTargetScreenPos = value.UseTargetScreenPos;
			AttachTarget = attachTarget;
			if (!IsInitPositionRef)
			{
				IsInitPositionRef = true;
				UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
				UiRootSize = Vector2D.Create((double)((uiRootItem != null) ? uiRootItem.GetWidth() : 0f), (double)((uiRootItem != null) ? uiRootItem.GetHeight() : 0f));
				PointTransform = Vector2D.Create(1.0, -1.0);
				UiPositionOffset = Vector2D.Create(value.Location.X, value.Location.Y);
				OffsetRotator = Rotator.Create((float)value.Rotation.X, (float)value.Rotation.Y, (float)value.Rotation.Z);
			}
			UpdateScreenPosition();
			IsAttaching = true;
			SetUiActive(visibility: true);
		}
	}

	protected void UpdateScreenPosition()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		if (AttachTarget == null || !((UnrealObject)AttachTarget).IsValid())
		{
			return;
		}
		TsCharacterController? characterController = Global.CharacterController;
		FVectorDouble val = AttachTarget.D_K2_GetActorLocation();
		if (!UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref ScreenPositionRef, false))
		{
			return;
		}
		FVector2D screenPositionRef = ScreenPositionRef;
		((APlayerController)Global.CharacterController).GetViewportSize(ref ViewportSizeX, ref ViewportSizeY);
		int viewportSizeX = ViewportSizeX;
		if (UiRootSize != null && PointTransform != null && UiPositionOffset != null)
		{
			Vector2D val2 = Vector2D.Create();
			val2.FromUeVector2D((IVector2D)(object)screenPositionRef);
			val2.MultiplyEqual((double)(float)(UiRootSize.X / (double)viewportSizeX));
			Vector2D val3 = Vector2D.Create();
			UiRootSize.Multiply(0.5, val3);
			val2.SubtractionEqual(val3);
			val2.MultiplyEqual(PointTransform);
			val2.AdditionEqual(UiPositionOffset);
			UUIItem attachRootItem = GetAttachRootItem();
			if (attachRootItem != null)
			{
				attachRootItem.SetAnchorOffset(val2.ToUeVector2D(false));
			}
			if (OffsetRotator != null && attachRootItem != null)
			{
				FRotator val4 = OffsetRotator.ToUeRotator();
				attachRootItem.SetUIRelativeRotation(ref val4);
			}
		}
	}

	protected void UpdateScale()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		if (AttachTarget == null || ScaleCurve == null || TargetLocation == null || ScaleVector == null)
		{
			return;
		}
		Vector cameraLocation = CameraController.Instance.MainModel.CameraLocation;
		FVectorDouble val = AttachTarget.D_K2_GetActorLocation();
		TargetLocation.FromUeVector(ref val);
		double num = Vector.DistSquared(cameraLocation, TargetLocation);
		_ = CommonQteModel.Instance?.IsRefreshMode ?? false;
		float floatValue = ScaleCurve.GetFloatValue((float)num);
		if (!(floatValue <= 0f) && Math.Abs((float)(ScaleVector.Z - (double)floatValue)) > 0.01f)
		{
			ScaleVector.X = floatValue;
			ScaleVector.Y = floatValue;
			ScaleVector.Z = floatValue;
			UUIItem? attachRootItem = GetAttachRootItem();
			if (attachRootItem != null)
			{
				FVector val2 = ScaleVector.ToUeVectorOld();
				attachRootItem.SetUIRelativeScale3D(ref val2);
			}
		}
	}

	protected void ClearTickTimer()
	{
		if (TickTimer != null)
		{
			TimerSystem.Instance.Remove(TickTimer);
			TickTimer = null;
		}
	}

	protected UUIItem? GetAttachRootItem()
	{
		return AttachRootItem ?? GetOriginalItem();
	}

	protected void SetAttachRootItem(UUIItem? item)
	{
		AttachRootItem = item;
	}

	public override void Reattach(CommonQteContextBase context)
	{
		IsInitPositionRef = false;
		if (IsUseTargetScreenPos)
		{
			AttachToTargetScreenPos(context);
		}
		else
		{
			AttachToTarget(context);
		}
	}

	protected virtual void RefreshUiOffset()
	{
	}

	protected CommonQteItemBase()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
	}
}
