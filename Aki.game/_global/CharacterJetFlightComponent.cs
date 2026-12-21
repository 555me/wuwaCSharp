using System;
using System.Collections.Generic;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class CharacterJetFlightComponent : EntityComponent, IMoveDebugToggle
{
	private enum EHitExitReason
	{
		None,
		ForwardHit,
		GroundHit
	}

	[StaticVariableRuleIgnore]
	private const float FOCUS_INPUT_ANGLE_SCALE = 30f;

	internal const double FORWARD_HIT_EXIT_COS = -0.866;

	private const double GROUND_HIT_EXIT_COS = 0.866;

	private const float HIT_EXIT_DURATION = 1000f;

	private const float JET_FLIGHT_CAPSULE_SIZE = 60f;

	private const int SWITCH_FOCUS_MODE_SKILL_ID = 71011003;

	[StaticVariableRuleIgnore]
	private static readonly int FOCUS_MODE_TAG = GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行.专注模式"];

	[StaticVariableRuleIgnore]
	private static readonly int DISABLE_FOCUS_TAG = GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用专注模式"];

	protected CharacterActorComponent? ActorComp;

	protected CharacterMoveComponent? MoveComponent;

	protected BaseTagComponent? TagComponent;

	protected BaseSplineMoveComponent? SplineMoveComponent;

	private UKuroCustomMovementJetFlight? JetFlightExtension;

	private int? SelfDisableHandle;

	private int? CapsuleSizeHandle;

	private readonly Rotator CameraRotator = new Rotator();

	private readonly Vector CameraForwardWorld = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector HitNormal = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector MoveDirection = Vector.Create(0.0, 0.0, 0.0);

	private float HitExitElapsed;

	private readonly List<ITagTask> FocusTagTasks = new List<ITagTask>();

	private int RemoveFocusProcessId;

	private int EnergyDepletedFallingProcessId;

	public float CurrentPitch
	{
		get
		{
			UKuroCustomMovementJetFlight? jetFlightExtension = JetFlightExtension;
			if (jetFlightExtension == null)
			{
				return 0f;
			}
			return jetFlightExtension.GetCurrentPitch();
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	public FVector GetInputByDirection(in FVector worldDirection, float angleScale, bool clampInput = true)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		UKuroCustomMovementJetFlight? jetFlightExtension = JetFlightExtension;
		if (jetFlightExtension == null)
		{
			return Vector.ZeroVector;
		}
		return jetFlightExtension.GetInputByDirection(ref worldDirection, angleScale, clampInput);
	}

	public void SetZeroInputPitch(float zeroInputPitch)
	{
		UKuroCustomMovementJetFlight? jetFlightExtension = JetFlightExtension;
		if (jetFlightExtension != null)
		{
			jetFlightExtension.SetZeroInputPitch(zeroInputPitch);
		}
	}

	public void SetPitch(float pitch)
	{
		UKuroCustomMovementJetFlight? jetFlightExtension = JetFlightExtension;
		if (jetFlightExtension != null)
		{
			jetFlightExtension.SetPitch(pitch, pitch);
		}
	}

	protected override bool OnStart()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		MoveComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterMoveComponent>();
		TagComponent = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		SplineMoveComponent = ((EntityComponent)this).Entity.GetComponent<BaseSplineMoveComponent>();
		CharacterMoveComponent? moveComponent = MoveComponent;
		object obj;
		if (moveComponent == null)
		{
			obj = null;
		}
		else
		{
			UCharacterMovementComponent? characterMovement = moveComponent.CharacterMovement;
			obj = ((characterMovement != null) ? characterMovement.KuroRegisterCustomMovementExtension((byte)17, TSubclassOf<UKuroCustomMovementExtension>.op_Implicit(UKuroCustomMovementJetFlight.StaticClass()), false) : null);
		}
		JetFlightExtension = (UKuroCustomMovementJetFlight?)((obj is UKuroCustomMovementJetFlight) ? obj : null);
		MoveComponent?.RegisterDebugToggle(this);
		EventSystem.Instance.AddWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnMovementModeChanged);
		EventSystem.Instance.AddWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.OnSkillEnd, OnSkillEnd);
		ListenFocusTags();
		RefreshSelfEnable();
		return true;
	}

	private void OnSkillEnd(int entityId, int skillId)
	{
		if (skillId == 71011003 && ActorComp.IsAutonomousProxy)
		{
			BaseTagComponent tagComponent = TagComponent;
			if (!tagComponent.HasTag(DISABLE_FOCUS_TAG))
			{
				bool p = tagComponent.HasTag(FOCUS_MODE_TAG);
				EventSystem.Instance.Emit(EEventName.MechaFlyControlModeChangedByShortcut, p);
			}
		}
	}

	private void ListenFocusTags()
	{
		if (TagComponent != null)
		{
			ITagTask tagTask = TagComponent.ListenForTagAddOrRemove(FOCUS_MODE_TAG, OnFocusModeTagSwitched);
			if (tagTask != null)
			{
				FocusTagTasks.Add(tagTask);
			}
			ITagTask tagTask2 = TagComponent.ListenForTagAddOrRemove(DISABLE_FOCUS_TAG, OnDisableFocusTagSwitched);
			if (tagTask2 != null)
			{
				FocusTagTasks.Add(tagTask2);
			}
		}
	}

	private void OnFocusModeTagSwitched(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent != null && tagComponent.HasTag(DISABLE_FOCUS_TAG) && RemoveFocusProcessId == 0)
			{
				RemoveFocusProcessId = TickProcessSystem.Instance.RegisterOnceTickProcess((ETickingGroup)5, true, (Action<float>)OnDeferredRemoveFocusMode);
			}
		}
	}

	private void OnDeferredRemoveFocusMode(float deltaTime)
	{
		RemoveFocusProcessId = 0;
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(DISABLE_FOCUS_TAG))
		{
			RemoveFocusMode("禁用专注模式中新增了专注模式Tag");
		}
	}

	private void OnDisableFocusTagSwitched(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			RemoveFocusMode("新增了禁用专注模式Tag");
		}
	}

	private void RemoveFocusMode(string reason)
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(FOCUS_MODE_TAG))
		{
			TagComponent.RemoveTag(FOCUS_MODE_TAG);
		}
	}

	protected override bool OnEnd()
	{
		MoveComponent?.UnregisterDebugToggle(this);
		EventSystem.Instance.RemoveWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnMovementModeChanged);
		EventSystem.Instance.RemoveWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.OnSkillEnd, OnSkillEnd);
		if (RemoveFocusProcessId != 0)
		{
			TickProcessSystem.Instance.UnregisterTickProcess(RemoveFocusProcessId);
			RemoveFocusProcessId = 0;
		}
		if (EnergyDepletedFallingProcessId != 0)
		{
			TickProcessSystem.Instance.UnregisterTickProcess(EnergyDepletedFallingProcessId);
			EnergyDepletedFallingProcessId = 0;
		}
		foreach (ITagTask focusTagTask in FocusTagTasks)
		{
			focusTagTask.EndTask();
		}
		FocusTagTasks.Clear();
		ActorComp = null;
		MoveComponent = null;
		TagComponent = null;
		SplineMoveComponent = null;
		return true;
	}

	public void SetMoveDebug(bool debugLog, bool debugDraw)
	{
		UKuroCustomMovementJetFlight? jetFlightExtension = JetFlightExtension;
		if (jetFlightExtension != null && ((UnrealObject)jetFlightExtension).IsValid())
		{
			JetFlightExtension.bDebugLog = debugLog;
			JetFlightExtension.bDebugDraw = debugDraw;
		}
	}

	protected override void OnActivate()
	{
		CharacterConfigComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterConfigComponent>();
		if (component != null && JetFlightExtension != null)
		{
			string customMovementDataTablePath = CharacterConfigComponent.GetCustomMovementDataTablePath(MoveComponent, (EKuroCustomMovementMode)17);
			if (string.IsNullOrEmpty(customMovementDataTablePath))
			{
				Log.Instance.Warn((ELogModule)85, (ELogAuthor)6, "[CharacterJetFlightComponent] CustomMovmentDataTable 无效，仅初始化 ConfigHelper", default(ReadOnlySpan<(string, object)>));
			}
			component.RegisterConfig(JetFlightExtension.JetFlightConfigHelper, (UObject?)(object)JetFlightExtension, customMovementDataTablePath);
		}
	}

	protected override void OnEnable()
	{
		HitExitElapsed = 0f;
		CapsuleSizeHandle = ActorComp?.SetRadiusAndHalfHeight(60f, 60f);
		RefreshInput();
	}

	protected override void OnDisable(string reason)
	{
		if (CapsuleSizeHandle.HasValue)
		{
			ActorComp?.ResetCapsuleRadiusAndHeight(bFixLocationOnSet: false, CapsuleSizeHandle.Value);
			CapsuleSizeHandle = null;
		}
	}

	protected override void OnTick(float deltaTime)
	{
		RefreshInput();
		CheckHitExit(deltaTime);
	}

	private void CheckHitExit(float deltaTime)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		EHitExitReason hitExitReason = GetHitExitReason();
		if (hitExitReason == EHitExitReason.None)
		{
			HitExitElapsed = 0f;
			return;
		}
		HitExitElapsed += deltaTime;
		if (HitExitElapsed > 1000f)
		{
			UCharacterMovementComponent val = MoveComponent?.CharacterMovement;
			AActor val2 = ((val != null) ? val.Kuro_GetBlockActorWhenMove() : null);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("Reason", hitExitReason);
			buffer[1] = ("BlockActor", ((val2 != null) ? ((UnrealUObject)val2).GetPathName() : null) ?? "None");
			ref(string, object) reference = ref buffer[2];
			object obj;
			if (val2 == null)
			{
				obj = null;
			}
			else
			{
				UClassStackOnlyPtr val3 = ((UnrealUObject)val2).GetClass();
				obj = val3.GetName();
			}
			if (obj == null)
			{
				obj = "None";
			}
			reference = ("BlockActorClass", obj);
			buffer[3] = ("BlockHitIndex", (val != null) ? val.Kuro_GetKuroBlockHitIndexWhenMove() : 0);
			buffer[4] = ("HitNormal", HitNormal);
			buffer[5] = ("MoveDirection", MoveDirection);
			instance.Info((ELogModule)85, (ELogAuthor)6, "[CharacterJetFlightComponent]持续阻挡退出喷射飞行", (ReadOnlySpan<(string, object)>)buffer);
			HitExitElapsed = 0f;
			ExitJetFlight(hitExitReason);
		}
	}

	private EHitExitReason GetHitExitReason()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent val = MoveComponent?.CharacterMovement;
		if (val == null)
		{
			return EHitExitReason.None;
		}
		Vector hitNormal = HitNormal;
		FVector val2 = val.Kuro_GetBlockDirectWhenMove();
		hitNormal.FromUeVector(ref val2);
		if (!HitNormal.Normalize(9.99999993922529E-09))
		{
			return EHitExitReason.None;
		}
		Vector moveDirection = MoveDirection;
		val2 = ((UMovementComponent)val).Velocity;
		moveDirection.FromUeVector(ref val2);
		if (!MoveDirection.Normalize(9.99999993922529E-09))
		{
			return EHitExitReason.None;
		}
		if (MoveDirection.DotProduct(HitNormal) < -0.866)
		{
			return EHitExitReason.ForwardHit;
		}
		if (!IsInFocusMode() && GravityUtils.Instance.GetZnInGravityForActor(ActorComp, HitNormal) > 0.866 && ActorComp.GetInputDirect(EInputDirectSpace.Relative).X < 0.0)
		{
			return EHitExitReason.GroundHit;
		}
		return EHitExitReason.None;
	}

	private void ExitJetFlight(EHitExitReason reason)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		string context = reason switch
		{
			EHitExitReason.ForwardHit => "[CharacterJetFlightComponent]迎面撞击退出喷射飞行", 
			EHitExitReason.GroundHit => "[CharacterJetFlightComponent]俯冲撞地退出喷射飞行", 
			_ => "[CharacterJetFlightComponent]撞击退出喷射飞行", 
		};
		ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 16,
			Context = context
		});
	}

	private void RefreshInput()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (JetFlightExtension != null)
		{
			if (IsInFocusMode())
			{
				RefreshFocusInput();
				return;
			}
			Vector inputDirect = ActorComp.GetInputDirect(EInputDirectSpace.Relative);
			UKuroCustomMovementJetFlight? jetFlightExtension = JetFlightExtension;
			FVector val = inputDirect.ToUeVectorOld();
			jetFlightExtension.SetDirectionInput(ref val);
		}
	}

	public bool IsInFocusMode()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		if (TagComponent == null)
		{
			return false;
		}
		if (TagComponent.HasTag(DISABLE_FOCUS_TAG))
		{
			return false;
		}
		BaseSplineMoveComponent? splineMoveComponent = SplineMoveComponent;
		if (splineMoveComponent != null && (int)splineMoveComponent.CurrentSplineMoveType == 5)
		{
			return false;
		}
		return TagComponent.HasTag(FOCUS_MODE_TAG);
	}

	private void RefreshFocusInput()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		CameraController.Instance.GetCameraRotation(CameraRotator);
		CameraRotator.Vector(CameraForwardWorld);
		UKuroCustomMovementJetFlight? jetFlightExtension = JetFlightExtension;
		FVector val = CameraForwardWorld.ToUeVectorOld();
		FVector inputByDirection = jetFlightExtension.GetInputByDirection(ref val, 30f, true);
		JetFlightExtension.SetDirectionInput(ref inputByDirection);
	}

	private void OnMovementModeChanged(int charId, EMovementMode prevMovementMode, EMovementMode newMovementMode, byte prevCustomMode, byte newCustomMode)
	{
		if (IsOwnMode())
		{
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent != null && tagComponent.HasTag(CharacterHoverComponentConstant.ENERGY_DEPLETED_TAG_ID) && EnergyDepletedFallingProcessId == 0)
			{
				EnergyDepletedFallingProcessId = TickProcessSystem.Instance.RegisterOnceTickProcess((ETickingGroup)5, true, (Action<float>)OnDeferredEnterFalling);
			}
		}
		RefreshSelfEnable();
		TryApplyDefaultFocusMode();
	}

	private void OnDeferredEnterFalling(float deltaTime)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		EnergyDepletedFallingProcessId = 0;
		if (!IsOwnMode())
		{
			return;
		}
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(CharacterHoverComponentConstant.ENERGY_DEPLETED_TAG_ID))
		{
			CharacterHoverComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterHoverComponent>();
			if (component != null && component.CheckLowAltitude())
			{
				ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)6,
					CustomMode = 16,
					Context = "[CharacterJetFlightComponent]能量耗尽且不处于低空时退出喷射飞行"
				});
			}
			else
			{
				ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					Context = "[CharacterJetFlightComponent]能量耗尽且不处于低空时退出喷射飞行"
				});
			}
		}
	}

	private void TryApplyDefaultFocusMode()
	{
		if (TagComponent != null && IsOwnMode() && GameSettingsManager.Instance.GetCurrentValue(EFunction.MechaFlyDefaultControlMode, isLog: false) == 0)
		{
			TagComponent.AddTag(FOCUS_MODE_TAG);
		}
	}

	public bool IsOwnMode()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent val = MoveComponent?.CharacterMovement;
		if (val == null)
		{
			return false;
		}
		if (val.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6))
		{
			return val.CustomMovementMode == 17;
		}
		return false;
	}

	private void RefreshSelfEnable()
	{
		bool flag = IsOwnMode();
		bool hasValue = SelfDisableHandle.HasValue;
		if (flag & hasValue)
		{
			((EntityComponent)this).Enable(SelfDisableHandle, "CharacterJetFlightComponent自身进入喷射飞行模式");
			SelfDisableHandle = null;
		}
		else if (!flag && !hasValue)
		{
			SelfDisableHandle = ((EntityComponent)this).Disable("CharacterJetFlightComponent自身离开喷射飞行模式");
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterJetFlightComponent characterJetFlightComponent = (CharacterJetFlightComponent)(object)componentTemplate;
		if (characterJetFlightComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterJetFlightComponent.MoveComponent == null)
		{
			MoveComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComponent), "MoveComponent"))
		{
			return false;
		}
		if (characterJetFlightComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (characterJetFlightComponent.SplineMoveComponent == null)
		{
			SplineMoveComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SplineMoveComponent), "SplineMoveComponent"))
		{
			return false;
		}
		if (characterJetFlightComponent.JetFlightExtension == null)
		{
			JetFlightExtension = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)JetFlightExtension), "JetFlightExtension"))
		{
			return false;
		}
		SelfDisableHandle = characterJetFlightComponent.SelfDisableHandle;
		CapsuleSizeHandle = characterJetFlightComponent.CapsuleSizeHandle;
		if (characterJetFlightComponent.CameraRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraRotator), "CameraRotator"))
		{
			return false;
		}
		if (characterJetFlightComponent.CameraForwardWorld != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraForwardWorld), "CameraForwardWorld"))
		{
			return false;
		}
		if (characterJetFlightComponent.HitNormal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HitNormal), "HitNormal"))
		{
			return false;
		}
		if (characterJetFlightComponent.MoveDirection != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveDirection), "MoveDirection"))
		{
			return false;
		}
		HitExitElapsed = characterJetFlightComponent.HitExitElapsed;
		if (characterJetFlightComponent.FocusTagTasks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FocusTagTasks), "FocusTagTasks"))
		{
			return false;
		}
		RemoveFocusProcessId = characterJetFlightComponent.RemoveFocusProcessId;
		EnergyDepletedFallingProcessId = characterJetFlightComponent.EnergyDepletedFallingProcessId;
		return true;
	}

	public CharacterJetFlightComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}
}
