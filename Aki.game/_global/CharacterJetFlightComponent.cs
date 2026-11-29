using System;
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

	private const double FORWARD_HIT_EXIT_COS = -0.866;

	private const double GROUND_HIT_EXIT_COS = 0.866;

	private const float HIT_EXIT_DURATION = 3000f;

	protected CharacterActorComponent? ActorComp;

	protected CharacterMoveComponent? MoveComponent;

	protected BaseTagComponent? TagComponent;

	protected BaseSplineMoveComponent? SplineMoveComponent;

	private UKuroCustomMovementJetFlight? JetFlightExtension;

	private int? SelfDisableHandle;

	private readonly Rotator CameraRotator = new Rotator();

	private readonly Vector CameraForwardWorld = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector HitNormal = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector MoveDirection = Vector.Create(0.0, 0.0, 0.0);

	private float HitExitElapsed;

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
		RefreshSelfEnable();
		return true;
	}

	protected override bool OnEnd()
	{
		MoveComponent?.UnregisterDebugToggle(this);
		EventSystem.Instance.RemoveWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnMovementModeChanged);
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
		RefreshInput();
	}

	protected override void OnTick(float deltaTime)
	{
		RefreshInput();
		CheckHitExit(deltaTime);
	}

	private void CheckHitExit(float deltaTime)
	{
		EHitExitReason hitExitReason = GetHitExitReason();
		if (hitExitReason == EHitExitReason.None)
		{
			HitExitElapsed = 0f;
			return;
		}
		HitExitElapsed += deltaTime;
		if (HitExitElapsed > 3000f)
		{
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
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		if (TagComponent == null)
		{
			return false;
		}
		if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用专注模式"]))
		{
			return false;
		}
		BaseSplineMoveComponent? splineMoveComponent = SplineMoveComponent;
		if (splineMoveComponent != null && (int)splineMoveComponent.CurrentSplineMoveType == 5)
		{
			return false;
		}
		return TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行.专注模式"]);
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
		RefreshSelfEnable();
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
		return true;
	}

	public CharacterJetFlightComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}
}
