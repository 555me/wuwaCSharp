using System;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game;
using CSharpScript.Game.Input;
using UnrealEngine;

public class CharacterSkillComponent : BaseSkillComponent, IStaticVariableResetter
{
	private const int ROLLING_GROUNDED_RECOVER_TIME = 600;

	private const float SKILL_INPUT_TURN_AROUND_THRESHOLD = 179f;

	private const float SKILL_INPUT_TURN_DIRECTION_OFFSET = 0.1f;

	[StaticVariableRuleIgnore]
	private static readonly Stat StatDoSkillBegin5;

	[StaticVariableRuleIgnore]
	private static readonly Stat StatDoSkillBegin6;

	[StaticVariableRuleIgnore]
	private static readonly Stat StatDoSkillBegin7;

	private CharacterMoveComponent? MoveComp;

	private CharacterUnifiedStateComponent? StateComp;

	private CharacterAnimationComponent? AnimComp;

	private CharacterInputComponent? InputComp;

	private static bool _isConfigInited;

	private static int _jumpPriority;

	private static int _glidePriority;

	private readonly Vector TmpCameraForward = Vector.Create();

	private readonly Vector TmpCameraUp = Vector.Create();

	private bool IsDisableTurnToInputDir;

	private TimerHandle? RollingGroundEndTimer;

	private float SkillElevationAngleInternal;

	private float LastActivateSkillTimeInternal;

	protected new CharacterActorComponent? ActorComp => base.ActorComp as CharacterActorComponent;

	public float SkillElevationAngle => SkillElevationAngleInternal;

	public float LastActivateSkillTime => LastActivateSkillTimeInternal;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	static CharacterSkillComponent()
	{
		StatDoSkillBegin5 = Stat.Create("DoSkillBegin5 SetAnimState", "", "");
		StatDoSkillBegin6 = Stat.Create("DoSkillBegin6 Target&Rotation", "", "");
		StatDoSkillBegin7 = Stat.Create("DoSkillBegin7 SetMoveState", "", "");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		if (!base.OnInitData())
		{
			return false;
		}
		base.ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		if (!_isConfigInited)
		{
			_jumpPriority = ConfigCommonParamById.GetIntConfig("jump_priority").GetValueOrDefault();
			_glidePriority = ConfigCommonParamById.GetIntConfig("fly_priority").GetValueOrDefault();
			_isConfigInited = true;
		}
		return true;
	}

	protected override bool OnInit()
	{
		if (!base.OnInit())
		{
			return false;
		}
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		StateComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterUnifiedStateComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		InputComp = ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>();
		return true;
	}

	protected override bool OnEnd()
	{
		if (!base.OnEnd())
		{
			return false;
		}
		SkillElevationAngleInternal = 0f;
		LastActivateSkillTimeInternal = 0f;
		if (RollingGroundEndTimer != null)
		{
			TimerSystem.Instance.Remove(RollingGroundEndTimer);
			RollingGroundEndTimer = null;
		}
		return true;
	}

	protected override void DoSkillBeginMoveAction(Skill skill, SSkillInfo info)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		StateComp.ExitHitState("释放技能");
		SetSkillTargetDirection(TEnumAsByte<ESkillTargetDirection>.op_Implicit(info.SkillDirection), TEnumAsByte<ESkillTargetPriority>.op_Implicit(info.SkillTarget.SkillTargetPriority));
		SetSkillMoveState(skill.SkillId, info);
		AnimComp?.StartForceDisableAnimOptimization(EForceDisableAnimOptimization.Skill, enableAutoCancel: false);
	}

	public void SetSkillTargetDirection(ESkillTargetDirection direction, ESkillTargetPriority priority = ESkillTargetPriority.摇杆方向优先)
	{
		BaseLockOnComponent? lockOnComp = LockOnComp;
		if (lockOnComp == null || !((EntityComponent)lockOnComp).Valid)
		{
			return;
		}
		switch (direction)
		{
		case ESkillTargetDirection.技能目标方向:
		{
			EntityHandle? skillTarget = SkillTarget;
			if (skillTarget != null && skillTarget.Valid)
			{
				TurnToSkillTarget();
			}
			else if (priority == ESkillTargetPriority.镜头方向优先_精准模式_)
			{
				TurnToCameraDir();
			}
			else
			{
				TurnToInputDir();
			}
			break;
		}
		case ESkillTargetDirection.摇杆方向:
			TurnToInputDir();
			break;
		case ESkillTargetDirection.相机方向:
			TurnToCameraDir();
			break;
		case ESkillTargetDirection.相机方向_水平_垂直_:
			TurnToCameraDirFully();
			break;
		case ESkillTargetDirection.角色方向:
		case ESkillTargetDirection.技能目标方向_载具专用_:
			break;
		}
	}

	public void SetDisableTurnToInputDir(bool disable)
	{
		IsDisableTurnToInputDir = disable;
		CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, $"SetDisableTurnToInputDir: {disable}", default(ReadOnlySpan<(string, object)>));
	}

	private void TurnToInputDir()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDisableTurnToInputDir && ActorComp.IsAutonomousProxy && IsHasInputDir())
		{
			CharacterInputComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>();
			if (component == null || component.InputDirectSpace != EInputDirectSpace.Relative)
			{
				MathUtils.Instance.LookRotationUpFirst(ActorComp.InputDirectProxy, MoveComp.GravityUp, (object)TmpRotator);
				TmpTransform.Set((IVector)(object)ActorComp.ActorLocationProxy, (IQuat)(object)TmpRotator.Quaternion((Quat)null), (IVector)(object)ActorComp.ActorScaleProxy);
				ActorComp.SetActorTransform(TmpTransform.ToUeTransform(), "释放技能.转向输入方向", sweep: false, ESetRotationPriority.Skill);
			}
		}
	}

	public bool IsHasInputDir()
	{
		if (!CheckIsLoaded())
		{
			return false;
		}
		Vector inputDirectProxy = ActorComp.InputDirectProxy;
		if (0.0 < Math.Abs(inputDirectProxy.X) || 0.0 < Math.Abs(inputDirectProxy.Y))
		{
			return true;
		}
		return false;
	}

	private void TurnToCameraDir()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		Rotator tmpRotator = TmpRotator;
		FRotator cameraRotation = Global.CharacterCameraManager.GetCameraRotation();
		tmpRotator.FromUeRotator(ref cameraRotation);
		TmpRotator.Vector(TmpVector);
		MathUtils.Instance.LookRotationUpFirst(TmpVector, ActorComp?.MoveComp?.GravityUp ?? Vector.UpVectorProxy, (object)TmpRotator);
		TmpTransform.Set((IVector)(object)ActorComp.ActorLocationProxy, (IQuat)(object)TmpRotator.Quaternion((Quat)null), (IVector)(object)ActorComp.ActorScaleProxy);
		ActorComp.SetActorTransform(TmpTransform.ToUeTransform(), "释放技能.转向摄像机方向", sweep: false, ESetRotationPriority.Skill);
	}

	private void TurnToSkillTarget()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (SkillTarget != null)
		{
			Vector tmpVector = TmpVector;
			FTransformDouble targetTransform = GetTargetTransform();
			FVectorDouble location = targetTransform.GetLocation();
			tmpVector.FromUeVector(ref location);
			TmpVector.SubtractionEqual(ActorComp.ActorLocationProxy);
			MathUtils.Instance.LookRotationUpFirst(TmpVector, ActorComp?.MoveComp?.GravityUp ?? Vector.UpVectorProxy, (object)TmpRotator);
			ActorComp.SetActorRotation(TmpRotator.ToUeRotator(), "释放技能.转向技能目标", sweep: false);
		}
	}

	private void TurnToCameraDirFully()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		Rotator tmpRotator = TmpRotator;
		FRotator cameraRotation = Global.CharacterCameraManager.GetCameraRotation();
		tmpRotator.FromUeRotator(ref cameraRotation);
		TmpRotator.Vector(TmpCameraForward);
		if (TmpCameraForward.Normalize(9.99999993922529E-09))
		{
			TmpCameraUp.DeepCopy(ActorComp?.MoveComp?.GravityUp ?? Vector.UpVectorProxy);
			if (!TmpCameraUp.Normalize(9.99999993922529E-09) || Vector.Parallel(TmpCameraForward, TmpCameraUp, 0.999845027923584))
			{
				TmpCameraUp.DeepCopy((Math.Abs(TmpCameraForward.Z) < 0.9) ? Vector.UpVectorProxy : Vector.ForwardVectorProxy);
			}
			MathUtils.Instance.LookRotationForwardFirst(TmpCameraForward, TmpCameraUp, (object)TmpRotator);
			TmpTransform.Set((IVector)(object)ActorComp.ActorLocationProxy, (IQuat)(object)TmpRotator.Quaternion((Quat)null), (IVector)(object)ActorComp.ActorScaleProxy);
			ActorComp.SetActorTransform(TmpTransform.ToUeTransform(), "释放技能.完全转向摄像机方向", sweep: false, ESetRotationPriority.Skill);
		}
	}

	private void SetSkillMoveState(int skillId, SSkillInfo info)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (info.WalkOffLedge)
		{
			MoveComp.SetWalkOffLedgeRecord(walkOff: false);
		}
		if (info.SkillStepUp)
		{
			MoveComp.SetStepUpParamsRecord(reset: false);
		}
		if (1 == info.GroupId)
		{
			if (MoveComp != null && MoveComp.CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6))
			{
				switch (MoveComp.CharacterMovement.CustomMovementMode)
				{
				case 2:
				{
					CharacterGlideComponent component2 = ((EntityComponent)this).Entity.GetComponent<CharacterGlideComponent>();
					if (((EntityComponent)component2).Valid)
					{
						component2.ExitGlideState("Skill");
					}
					break;
				}
				case 7:
				{
					CharacterGlideComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterGlideComponent>();
					if (((EntityComponent)component).Valid)
					{
						component.ExitSoarState((EMovementMode)3, "Skill");
					}
					break;
				}
				}
			}
			switch (StateComp.MoveState)
			{
			case ECharMoveState.Sprint:
				if (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.闪避"]))
				{
					int value = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持"];
					TagComp.RemoveTag(value);
					BuffComp?.RemoveBuffByTag(value, $"技能{skillId}结束移动");
					StateComp.SetMoveState(ECharMoveState.Run);
				}
				break;
			case ECharMoveState.WalkStop:
			case ECharMoveState.RunStop:
			case ECharMoveState.SprintStop:
				StateComp.SetMoveState(ECharMoveState.Stand);
				break;
			}
		}
		MoveComp.CharacterMovement.OverrideTerminalVelocity = 99999f;
		MoveComp.SetFallingHorizontalMaxSpeed(99999f);
	}

	protected override void DoSkillEndMoveAction(SSkillInfo info)
	{
		if (info.WalkOffLedge)
		{
			MoveComp.SetWalkOffLedgeRecord(walkOff: true);
		}
		if (info.SkillStepUp)
		{
			MoveComp.SetStepUpParamsRecord(reset: true);
		}
		MoveComp.CharacterMovement.OverrideTerminalVelocity = 0f;
		MoveComp.ClearFallingHorizontalMaxSpeed();
		AnimComp?.CancelForceDisableAnimOptimization(EForceDisableAnimOptimization.Skill);
	}

	protected override void OnBeforePlaySkillMontage()
	{
		StateComp.ExitHitState("播放技能蒙太奇");
	}

	public override UAnimInstance? GetMainAnimInstance()
	{
		return AnimComp.GetAnimInstance();
	}

	public void RollingGrounded()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		IsMainSkillReadyEnd = false;
		RollingGroundEndTimer = TimerSystem.Instance.Delay((TTimerAction)RollingGroundedDelay, 600f, (Stat)null, (string)null, true, 1f);
		if (StateComp.PositionState == ECharPositionState.Ground)
		{
			StateComp.SetMoveState(ECharMoveState.LandRoll);
		}
	}

	private void RollingGroundedDelay(float delta)
	{
		if (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]))
		{
			CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "疑难杂症debug日志，RollingGroundedDelay", default(ReadOnlySpan<(string, object)>));
			IsMainSkillReadyEnd = true;
		}
		RollingGroundEndTimer = null;
	}

	private Vector GetSkillInputTurnDirect(Vector direct)
	{
		float valueOrDefault = (InputComp?.QueryInputAxis(EInputAxis.MoveRight)).GetValueOrDefault();
		if (MathUtils.Instance.IsNearlyZero((double)valueOrDefault, (double?)null))
		{
			return direct;
		}
		Vector gravityUp = MoveComp.GravityUp;
		if (Math.Abs(MathUtils.Instance.SignedAngleOnPlaneDeg((IVector)(object)ActorComp.ActorForwardProxy, (IVector)(object)direct, (IVector)(object)gravityUp)) < 179.0)
		{
			return direct;
		}
		direct.RotateAngleAxis((double)((valueOrDefault > 0f) ? (-0.1f) : 0.1f), gravityUp, TmpVector);
		return TmpVector;
	}

	public bool UpdateAllSkillRotator(float deltaSeconds)
	{
		if (!CheckIsLoaded() || MoveComp == null)
		{
			return false;
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"]))
		{
			return false;
		}
		if (!SkillCanRotateInternal)
		{
			return false;
		}
		bool isMoveAutonomousProxy = ActorComp.IsMoveAutonomousProxy;
		bool flag = TagComp.HasTag(GameplayTagDefine.EGameplayTagId["GameplayCue.Monster.Common.俯仰角追踪开启"]);
		if (!isMoveAutonomousProxy && !flag)
		{
			return false;
		}
		float speed = Math.Abs(SkillRotateSpeedInternal);
		if (SkillRotateToTargetInternal)
		{
			Vector currentSkillRotateDirect = GetCurrentSkillRotateDirect();
			if (currentSkillRotateDirect.IsNearlyZero(9.999999747378752E-05))
			{
				return false;
			}
			if (flag)
			{
				MathUtils.Instance.LookRotationForwardFirst(currentSkillRotateDirect, ActorComp?.MoveComp?.GravityUp ?? Vector.UpVectorProxy, (object)TmpRotator);
				MoveComp.UpdateLevitationRotation((IRotator)(object)TmpRotator, speed, deltaSeconds, clearMeshRotationBuffer: false, "Skill.UpdateAllSkillRotator", influenceByTimeDilation: true, !isMoveAutonomousProxy);
			}
			else
			{
				MathUtils.Instance.LookRotationUpFirst(currentSkillRotateDirect, ActorComp?.MoveComp?.GravityUp ?? Vector.UpVectorProxy, (object)TmpRotator);
				MoveComp.SmoothCharacterRotation((IRotator)(object)TmpRotator, speed, deltaSeconds, clearMeshRotationBuffer: false, "Skill.UpdateAllSkillRotator");
			}
		}
		else if (flag)
		{
			MoveComp.UpdateLevitationRotation((IRotator)(object)ActorComp.InputRotatorProxy, speed, deltaSeconds, clearMeshRotationBuffer: false, "Skill.UpdateAllSkillRotator", influenceByTimeDilation: true, !isMoveAutonomousProxy);
		}
		else
		{
			Vector skillInputTurnDirect = GetSkillInputTurnDirect(ActorComp.InputFacingProxy);
			MathUtils.Instance.LookRotationUpFirst(skillInputTurnDirect, MoveComp.GravityUp, (object)TmpRotator);
			MoveComp.SmoothCharacterRotation((IRotator)(object)TmpRotator, speed, deltaSeconds, clearMeshRotationBuffer: false, "Skill.UpdateAllSkillRotator");
		}
		return true;
	}

	public bool CheckJumpCanInterrupt()
	{
		return DoCheckInterrupt(1, _jumpPriority);
	}

	public bool CheckGlideCanInterrupt()
	{
		return DoCheckInterrupt(1, _glidePriority);
	}

	public void SetSkillElevationAngle(float angle)
	{
		SkillElevationAngleInternal = angle;
	}

	public void SetLastActivateSkillTime(float time)
	{
		LastActivateSkillTimeInternal = time;
	}

	public static void CreateStaticDefaultValue()
	{
		_isConfigInited = false;
		_jumpPriority = 0;
		_glidePriority = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		_isConfigInited = false;
		_jumpPriority = 0;
		_glidePriority = 0;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterSkillComponent characterSkillComponent = (CharacterSkillComponent)(object)componentTemplate;
		if (characterSkillComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterSkillComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		if (characterSkillComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (characterSkillComponent.InputComp == null)
		{
			InputComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputComp), "InputComp"))
		{
			return false;
		}
		if (characterSkillComponent.TmpCameraForward != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpCameraForward), "TmpCameraForward"))
		{
			return false;
		}
		if (characterSkillComponent.TmpCameraUp != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpCameraUp), "TmpCameraUp"))
		{
			return false;
		}
		IsDisableTurnToInputDir = characterSkillComponent.IsDisableTurnToInputDir;
		if (characterSkillComponent.RollingGroundEndTimer == null)
		{
			RollingGroundEndTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RollingGroundEndTimer), "RollingGroundEndTimer"))
		{
			return false;
		}
		SkillElevationAngleInternal = characterSkillComponent.SkillElevationAngleInternal;
		LastActivateSkillTimeInternal = characterSkillComponent.LastActivateSkillTimeInternal;
		return true;
	}
}
