using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class SpecialSkillAnimalFox(CharacterSpecialSkillComponent specialSkillComponent) : SpecialSkillBase(specialSkillComponent)
{
	private const string GROUND_TRACE_PROFILE = "FoxJumpGround";

	private const float DEFAULT_GRAVITY_SCALE = 2f;

	private const float SPEED_REDUCE_ANGLE_THRESHOLD = 60f;

	private const float SPEED_REDUCE_MIN_RATIO = 0.3f;

	private const float SPEED_REDUCE_INTERP_SPEED = 5f;

	private const float EDGE_TRACE_FORWARD_DEFAULT = 250f;

	private const float EDGE_TRACE_DOWN_DEFAULT = 400f;

	private const float EDGE_CLIFF_CHECK_DEPTH_DEFAULT = 150f;

	private static readonly float EDGE_NORMAL_COS_THRESHOLD = (float)Math.Cos(0.5235987901687622);

	private const float EDGE_CHECK_INTERVAL_MAX = 2f;

	private const float EDGE_CHECK_INTERVAL_MIN = 0.25f;

	private const float EDGE_SPEED_THRESHOLD = 100f;

	private const string EDGE_TRACE_PROFILE = "FoxJumpEdge";

	private const float MECHANISM_DETECT_DISTANCE = 100f;

	private const float MECHANISM_CHECK_INTERVAL_MAX = 1f;

	private const float MECHANISM_CHECK_INTERVAL_MIN = 0.15f;

	private const float MECHANISM_SPEED_THRESHOLD = 100f;

	private bool HasSetWalkOffLedge;

	private BaseTagComponent? TagComp;

	private CharacterActorComponent? ActorComp;

	private CharacterInputComponent? InputComp;

	private bool MoveInputEnabled = true;

	private CharacterUnifiedStateComponent? StateComp;

	private CharacterAnimationComponent? AnimComp;

	private CodeAnimNotifyFoxPickUp? FoxPickUpAnimNotify;

	private CodeFunctionAnimalFoxPushBox? PushBoxCodeFunction;

	private float EdgeTraceForward = 250f;

	private float EdgeTraceDown = 400f;

	private float EdgeCliffCheckDepth = 150f;

	private readonly Vector EdgeTraceStart = Vector.Create();

	private readonly Vector EdgeTraceEnd = Vector.Create();

	private readonly Vector EdgeHitNormal = Vector.Create();

	public readonly Vector EdgeLandingPoint = Vector.Create();

	private float EdgeProbeTimer;

	public bool HasEdgeJumpTarget;

	private float MechanismProbeTimer;

	private bool MechanismDisableRunActive;

	private readonly List<EntityHandle> MechanismTmpHandles = new List<EntityHandle>();

	private float SpeedRatioByAngle = 1f;

	private float BaseMaxSpeed;

	private readonly Vector JumpTmpVec = Vector.Create();

	private float JumpSavedGravityScale = 2f;

	public int PickUpItemId;

	public int PushBoxEntityId;

	public int PushBoxSplineEntityId;

	public int PushBoxCollisionRadius;

	public string SendEntityEventOnSplineFinish = "";

	public int PushBoxRequestVersion;

	public int ReversePushSplineEntityId;

	public int ReversePushSeqEntityId;

	public string ReversePushSliderTag = "";

	public float ReversePushRadius;

	public int ReversePushRequestVersion;

	public bool HasJumpTarget;

	public Vector JumpTarget = Vector.Create();

	private readonly Vector TemporaryJumpTarget = Vector.Create();

	private bool HasTemporaryJumpTarget;

	private int TemporaryJumpTargetVersion;

	private ITagTask? TurnTagListener;

	private ITagTask? WalkSpeedTagListener;

	private ITagTask? RunSpeedTagListener;

	private ITagTask? SprintSpeedTagListener;

	private ITagTask? PushBoxTagListener;

	private ITagTask? DisableWalkTagListener;

	private ITagTask? DisableRunTagListener;

	private ITagTask? DisableEdgeProtectionTagListener;

	private bool DisableWalkActive;

	private bool DisableRunActive;

	private bool? LastDisableGaitIsDisableRun;

	private bool SavedIsWalkBeforeGaitRestriction;

	private bool GaitRestrictionLockActive;

	public override void OnStart()
	{
		EdgeTraceForward = ((float?)ConfigCommonParamById.GetIntConfig("HULI_EDGE_TRACE_FORWARD")) ?? 250f;
		EdgeTraceDown = ((float?)ConfigCommonParamById.GetIntConfig("HULI_EDGE_TRACE_DOWN")) ?? 400f;
		EdgeCliffCheckDepth = ((float?)ConfigCommonParamById.GetIntConfig("HULI_EDGE_CLIFF_CHECK_DEPYH")) ?? 150f;
		Entity ownerEntity = GetOwnerEntity();
		TagComp = ownerEntity.GetComponent<BaseTagComponent>();
		ActorComp = ownerEntity.GetComponent<CharacterActorComponent>();
		InputComp = ownerEntity.GetComponent<CharacterInputComponent>();
		StateComp = ownerEntity.GetComponent<CharacterUnifiedStateComponent>();
		AnimComp = ownerEntity.GetComponent<CharacterAnimationComponent>();
		ownerEntity.GetComponent<CharacterSkillComponent>()?.SetDisableTurnToInputDir(disable: true);
		RegisterCodeAnimNotify("Fox.JumpHeight", new CodeAnimNotifyFoxJumpHeight(this));
		RegisterCodeAnimNotify("Fox.TurnToTarget", new CodeAnimNotifyFoxTurnToTarget(this));
		RegisterCodeAnimNotify("Fox.JumpHorizontal", new CodeAnimNotifyFoxJumpHorizontal(this));
		FoxPickUpAnimNotify = new CodeAnimNotifyFoxPickUp(this);
		RegisterCodeAnimNotify("Fox.PickUp", FoxPickUpAnimNotify);
		RegisterCodeAnimNotify("Fox.JumpCurve", new CodeAnimNotifyFoxJumpCurve(this));
		RegisterCodeFunction(CodeFunctionAnimalFoxGetInputForwardAngle.FunctionName, new CodeFunctionAnimalFoxGetInputForwardAngle(this));
		PushBoxCodeFunction = new CodeFunctionAnimalFoxPushBox(this);
		RegisterCodeFunction(CodeFunctionAnimalFoxPushBox.FunctionName, PushBoxCodeFunction);
		RegisterCodeFunction(CodeFunctionAnimalFoxSetJumpTarget.FunctionName, new CodeFunctionAnimalFoxSetJumpTarget(this));
		RegisterCodeFunction(CodeFunctionAnimalFoxGetJumpTarget.FunctionName, new CodeFunctionAnimalFoxGetJumpTarget(this));
		RegisterCodeFunction(CodeFunctionAnimalFoxTrySwitchWalkRun.FunctionName, new CodeFunctionAnimalFoxTrySwitchWalkRun(this));
		RegisterTagListeners();
		EventSystem.Instance.Add<bool, bool, bool>(EEventName.OnChangeWalkOrRun, OnWalkRunChanged);
		InputComp?.SetMoveInputOuterRingEnabled(enabled: true);
	}

	public override void OnActivate()
	{
		RefreshEdgeProtection();
		RefreshMovementState();
	}

	public override void OnEnable()
	{
		base.OnEnable();
		MoveInputEnabled = true;
		RefreshMovementState();
	}

	public override void OnDisable()
	{
		MoveInputEnabled = false;
		InputComp?.SetInputAngleRanges(null);
		base.OnDisable();
	}

	public override void OnEnd()
	{
		MoveInputEnabled = false;
		InputComp?.SetInputAngleRanges(null);
		InputComp?.SetMoveInputOuterRingEnabled(enabled: false);
		Entity ownerEntity = GetOwnerEntity();
		PushBoxCodeFunction?.ForceStop();
		FoxPickUpAnimNotify?.Clear();
		EventSystem.Instance.Remove<bool, bool, bool>(EEventName.OnChangeWalkOrRun, OnWalkRunChanged);
		UnregisterTagListeners();
		TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.移动模式.走"]);
		TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.移动模式.跑"]);
		ownerEntity.GetComponent<CharacterSkillComponent>()?.SetDisableTurnToInputDir(disable: false);
		SetEdgeProtectionEnabled(enabled: false);
		ActorComp?.MoveComp?.ResetOverrideMaxSpeed();
		SpeedRatioByAngle = 1f;
		BaseMaxSpeed = 0f;
		ClearGaitRestrictions();
		MechanismProbeTimer = 0f;
		EdgeProbeTimer = 0f;
		ClearTemporaryJumpTarget();
		HasEdgeJumpTarget = false;
		TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.跳跃可用.自由下跳"]);
	}

	public override void OnTick(float delta)
	{
		base.OnTick(delta);
		TickSpeedReduceByAngle();
		TickEdgeDetect();
		TickMechanismDetect();
	}

	private float GetEdgeCheckInterval()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent val = ActorComp?.MoveComp?.CharacterMovement;
		if (val == null)
		{
			return 2f;
		}
		FVector velocity = ((UMovementComponent)val).Velocity;
		float num = (float)Math.Sqrt(velocity.X * velocity.X + velocity.Y * velocity.Y + velocity.Z * velocity.Z);
		float num2 = MathUtils.Instance.Clamp(num / 100f, 0f, 1f);
		return 2f + -1.75f * num2;
	}

	private bool ShouldSkipEdgeDetect()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent val = ActorComp?.MoveComp?.CharacterMovement;
		if (val == null || val.MovementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1))
		{
			return true;
		}
		if (HasJumpTarget)
		{
			return true;
		}
		CodeFunctionAnimalFoxPushBox? pushBoxCodeFunction = PushBoxCodeFunction;
		if (pushBoxCodeFunction != null && pushBoxCodeFunction.IsInPushInteraction)
		{
			return true;
		}
		return false;
	}

	private void TickEdgeDetect()
	{
		if (ShouldSkipEdgeDetect())
		{
			RemoveEdgeTag();
			EdgeProbeTimer = 0f;
			return;
		}
		EdgeProbeTimer += Time.Instance.DeltaTimeSeconds;
		if (EdgeProbeTimer < GetEdgeCheckInterval())
		{
			return;
		}
		EdgeProbeTimer = 0f;
		CharacterActorComponent actorComp = ActorComp;
		if (actorComp == null)
		{
			return;
		}
		Vector actorForwardProxy = actorComp.ActorForwardProxy;
		Vector actorLocationProxy = actorComp.ActorLocationProxy;
		float num = actorComp.ScaledRadius * 2f;
		float scaledRadius = actorComp.ScaledRadius;
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)actorComp.Actor;
		actorTrace.Radius = scaledRadius * 0.5f;
		((UTraceBaseElement)actorTrace).ActorsToIgnore.Empty(true);
		EdgeTraceStart.Set(actorLocationProxy.X + actorForwardProxy.X * (double)num, actorLocationProxy.Y + actorForwardProxy.Y * (double)num, actorLocationProxy.Z + actorForwardProxy.Z * (double)num);
		EdgeTraceEnd.DeepCopy(EdgeTraceStart);
		GravityUtils.Instance.AddZnInGravityForActor(actorComp, EdgeTraceEnd, scaledRadius - EdgeCliffCheckDepth);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)EdgeTraceStart);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)EdgeTraceEnd);
		if (TraceElementCommon.Instance.SphereTrace(actorTrace, "FoxJumpEdge") && ((UTraceBaseElement)actorTrace).HitResult.bBlockingHit)
		{
			RemoveEdgeTag();
			return;
		}
		EdgeTraceEnd.Set(EdgeTraceStart.X + actorForwardProxy.X * (double)EdgeTraceForward, EdgeTraceStart.Y + actorForwardProxy.Y * (double)EdgeTraceForward, EdgeTraceStart.Z + actorForwardProxy.Z * (double)EdgeTraceForward);
		GravityUtils.Instance.AddZnInGravityForActor(actorComp, EdgeTraceEnd, 0f - EdgeTraceDown);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)EdgeTraceStart);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)EdgeTraceEnd);
		bool flag = TraceElementCommon.Instance.SphereTrace(actorTrace, "FoxJumpEdge");
		UKuroHitResult hitResult = ((UTraceBaseElement)actorTrace).HitResult;
		if (flag && hitResult.bBlockingHit && !hitResult.bStartPenetrating)
		{
			TraceElementCommon.Instance.GetImpactNormal(hitResult, 0, (IVector)(object)EdgeHitNormal);
			Vector val = actorComp.MoveComp?.GravityUp ?? Vector.UpVectorProxy;
			if (EdgeHitNormal.DotProduct(val) >= (double)EDGE_NORMAL_COS_THRESHOLD)
			{
				TraceElementCommon.Instance.GetHitLocation(hitResult, 0, (IVector)(object)EdgeLandingPoint);
				SetEdgeTag();
				return;
			}
		}
		RemoveEdgeTag();
	}

	private void SetEdgeTag()
	{
		HasEdgeJumpTarget = true;
		BaseTagComponent? tagComp = TagComp;
		if (tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.跳跃可用.自由下跳"]))
		{
			TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.跳跃可用.自由下跳"]);
		}
	}

	private void RemoveEdgeTag()
	{
		HasEdgeJumpTarget = false;
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.跳跃可用.自由下跳"]))
		{
			TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.跳跃可用.自由下跳"]);
		}
	}

	private float GetMechanismCheckInterval()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent val = ActorComp?.MoveComp?.CharacterMovement;
		if (val == null)
		{
			return 1f;
		}
		FVector velocity = ((UMovementComponent)val).Velocity;
		float num = (float)Math.Sqrt(velocity.X * velocity.X + velocity.Y * velocity.Y + velocity.Z * velocity.Z);
		float num2 = MathUtils.Instance.Clamp(num / 100f, 0f, 1f);
		return 1f + -0.85f * num2;
	}

	private void TickMechanismDetect()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Invalid comparison between Unknown and I4
		UCharacterMovementComponent val = ActorComp?.MoveComp?.CharacterMovement;
		if (val == null || (val.MovementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1) && !MechanismDisableRunActive))
		{
			MechanismProbeTimer = 0f;
			return;
		}
		MechanismProbeTimer += Time.Instance.DeltaTimeSeconds;
		if (MechanismProbeTimer < GetMechanismCheckInterval())
		{
			return;
		}
		MechanismProbeTimer = 0f;
		CharacterActorComponent actorComp = ActorComp;
		if (actorComp == null)
		{
			return;
		}
		Vector actorLocationProxy = actorComp.ActorLocationProxy;
		CreatureModel.Instance.GetEntitiesInRangeWithLocation(actorLocationProxy, 100f, (EEntityTypeQuery)15, MechanismTmpHandles);
		bool flag = false;
		foreach (EntityHandle mechanismTmpHandle in MechanismTmpHandles)
		{
			WorldEntity? entity = mechanismTmpHandle.Entity;
			if (entity == null || !((ObjectBase)entity).Valid || !((Entity)mechanismTmpHandle.Entity).Active)
			{
				continue;
			}
			CreatureDataComponent component = ((Entity)mechanismTmpHandle.Entity).GetComponent<CreatureDataComponent>();
			if (component != null)
			{
				BaseInfoComponent? baseInfo = component.GetBaseInfo();
				Nullable val2;
				if (baseInfo == null)
				{
					val2 = null;
				}
				else
				{
					IEntityCategory category = baseInfo.Category;
					val2 = ((category != null) ? category.MechanismType : ((Nullable)null));
				}
				Nullable val3 = val2;
				if ((int)val3.GetValueOrDefault() == 11)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag && !MechanismDisableRunActive)
		{
			OnEnterMechanismRange();
		}
		else if (!flag && MechanismDisableRunActive)
		{
			OnExitMechanismRange();
		}
	}

	private void OnEnterMechanismRange()
	{
		SaveWalkModeBeforeFirstGaitRestriction();
		MechanismDisableRunActive = true;
		RefreshGaitRestriction();
	}

	private void OnExitMechanismRange()
	{
		MechanismDisableRunActive = false;
		RefreshGaitRestriction();
	}

	private void TickSpeedReduceByAngle()
	{
		if (ActorComp?.MoveComp == null)
		{
			return;
		}
		Vector val = ((InputComp != null) ? InputComp.GetWorldMoveDirectionCache() : ActorComp.InputDirectProxy);
		if (!val.IsNearlyZero(9.999999747378752E-05))
		{
			CharacterAnimationComponent? animComp = AnimComp;
			if (animComp != null)
			{
				UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
				if (((mainAnimInstance != null) ? new bool?(mainAnimInstance.HasKuroRootMotionAnim()) : ((bool?)null)) == true)
				{
					goto IL_007e;
				}
			}
			Vector actorForwardProxy = ActorComp.ActorForwardProxy;
			Vector val2 = ActorComp.MoveComp.GravityUp ?? Vector.UpVectorProxy;
			float num = Math.Abs((float)MathUtils.Instance.SignedAngleOnPlaneDeg((IVector)(object)actorForwardProxy, (IVector)(object)val, (IVector)(object)val2));
			float num2 = 0f;
			if (num <= 60f)
			{
				num2 = 1f;
			}
			else
			{
				float num3 = (num - 60f) / 120f;
				num2 = 1f - 0.7f * MathUtils.Instance.Clamp(num3, 0f, 1f);
			}
			if (num2 < SpeedRatioByAngle)
			{
				SpeedRatioByAngle = num2;
			}
			else
			{
				SpeedRatioByAngle = (float)MathUtils.Instance.InterpTo((double)SpeedRatioByAngle, (double)num2, (double)Time.Instance.DeltaTimeSeconds, 5.0);
			}
			if (SpeedRatioByAngle >= 1f)
			{
				SpeedRatioByAngle = 1f;
				ActorComp.MoveComp.SetOverrideMaxSpeed(BaseMaxSpeed);
			}
			else
			{
				ActorComp.MoveComp.SetOverrideMaxSpeed(BaseMaxSpeed * SpeedRatioByAngle);
			}
			return;
		}
		goto IL_007e;
		IL_007e:
		if (SpeedRatioByAngle != 1f)
		{
			SpeedRatioByAngle = 1f;
			ActorComp.MoveComp.SetOverrideMaxSpeed(BaseMaxSpeed);
		}
	}

	private float GetBaseSpeed()
	{
		BaseMoveComponent baseMoveComponent = ActorComp?.MoveComp;
		if ((UnrealScriptStructProxy)(object)baseMoveComponent?.MovementData == (UnrealScriptStructProxy)null || (UnrealScriptStructProxy)(object)baseMoveComponent.CurrentMovementSettings == (UnrealScriptStructProxy)null || StateComp == null)
		{
			return BaseMaxSpeed;
		}
		if (!StateComp.IsWalkMode)
		{
			BaseTagComponent? tagComp = TagComp;
			if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.快跑"]))
			{
				return baseMoveComponent.MovementData.CustomSetting00.Standing.SprintSpeed;
			}
		}
		if (!StateComp.IsWalkMode)
		{
			BaseTagComponent? tagComp2 = TagComp;
			if (tagComp2 != null && tagComp2.HasTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.慢跑"]))
			{
				return baseMoveComponent.MovementData.CustomSetting00.Standing.RunSpeed;
			}
		}
		if (StateComp.IsWalkMode)
		{
			BaseTagComponent? tagComp3 = TagComp;
			if (tagComp3 != null && tagComp3.HasTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.慢走"]))
			{
				return baseMoveComponent.MovementData.CustomSetting00.Standing.WalkSpeed;
			}
		}
		if (!StateComp.IsWalkMode)
		{
			return baseMoveComponent.CurrentMovementSettings.RunSpeed;
		}
		return baseMoveComponent.CurrentMovementSettings.WalkSpeed;
	}

	private void RefreshMovementState()
	{
		bool flag = StateComp?.IsWalkMode ?? false;
		if (flag)
		{
			TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.移动模式.跑"]);
			BaseTagComponent? tagComp = TagComp;
			if (tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.移动模式.走"]))
			{
				TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.移动模式.走"]);
			}
		}
		else
		{
			TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.移动模式.走"]);
			BaseTagComponent? tagComp2 = TagComp;
			if (tagComp2 == null || !tagComp2.HasTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.移动模式.跑"]))
			{
				TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.移动模式.跑"]);
			}
		}
		BaseMaxSpeed = GetBaseSpeed();
		if (MoveInputEnabled && InputComp != null && ActorComp?.MoveComp != null)
		{
			bool num = TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.转身中"]) ?? false;
			bool flag2 = PushBoxCodeFunction?.IsInPushInteraction ?? false;
			if (num | flag2)
			{
				InputComp.SetInputAngleRanges(null);
			}
			else if (!flag)
			{
				ActorComp.MoveComp.ResetTurnRate();
				InputComp.SetInputAngleRanges(new InputAngleRange[2]
				{
					new InputAngleRange
					{
						PassRangeStart = 210f,
						PassRangeEnd = 150f,
						ClampRangeStart = 285f,
						ClampRangeEnd = 75f
					},
					new InputAngleRange
					{
						PassRangeStart = 150f,
						PassRangeEnd = 210f,
						ClampRangeStart = 160f,
						ClampRangeEnd = 200f
					}
				});
			}
			else
			{
				InputComp.SetInputAngleRanges(new InputAngleRange[1]
				{
					new InputAngleRange
					{
						PassRangeStart = 0f,
						PassRangeEnd = 360f,
						ClampRangeStart = 285f,
						ClampRangeEnd = 75f
					}
				});
			}
		}
	}

	public void OnPushBoxInteractionStateChanged()
	{
		RefreshMovementState();
	}

	private void OnWalkRunChanged(bool lastIsWalk, bool isWalk, bool showUi)
	{
		RefreshMovementState();
	}

	private void SetEdgeProtectionEnabled(bool enabled)
	{
		if (HasSetWalkOffLedge != enabled)
		{
			BaseMoveComponent baseMoveComponent = ActorComp?.MoveComp;
			if (baseMoveComponent != null)
			{
				baseMoveComponent.SetPerchWalkOffLedgeRecord(!enabled);
				HasSetWalkOffLedge = enabled;
			}
		}
	}

	private void RefreshEdgeProtection()
	{
		BaseTagComponent? tagComp = TagComp;
		SetEdgeProtectionEnabled(tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.功能开关.禁用边缘保护"]));
	}

	private void OnDisableEdgeProtectionTagChanged(int tagId, bool tagExist)
	{
		RefreshEdgeProtection();
	}

	private bool HasAnyGaitRestriction()
	{
		if (!MechanismDisableRunActive && !DisableWalkActive)
		{
			return DisableRunActive;
		}
		return true;
	}

	private void SaveWalkModeBeforeFirstGaitRestriction()
	{
		if (!HasAnyGaitRestriction())
		{
			SavedIsWalkBeforeGaitRestriction = StateComp?.IsWalkMode ?? false;
		}
	}

	private bool? GetRestrictedWalkMode()
	{
		if (MechanismDisableRunActive)
		{
			return true;
		}
		if (LastDisableGaitIsDisableRun == true && DisableRunActive)
		{
			return true;
		}
		if (LastDisableGaitIsDisableRun == false && DisableWalkActive)
		{
			return false;
		}
		if (DisableRunActive)
		{
			return true;
		}
		if (DisableWalkActive)
		{
			return false;
		}
		return null;
	}

	private void RefreshGaitRestriction()
	{
		CharacterUnifiedStateComponent stateComp = StateComp;
		if (stateComp == null)
		{
			return;
		}
		bool? restrictedWalkMode = GetRestrictedWalkMode();
		if (!restrictedWalkMode.HasValue)
		{
			stateComp.MarkWalkOrRun(SavedIsWalkBeforeGaitRestriction, showUi: false, false);
			GaitRestrictionLockActive = false;
			return;
		}
		if (GaitRestrictionLockActive)
		{
			stateComp.MarkWalkOrRun(stateComp.IsWalkMode, showUi: false, false);
		}
		stateComp.MarkWalkOrRun(restrictedWalkMode.Value, showUi: false, true);
		GaitRestrictionLockActive = true;
	}

	private void ClearGaitRestrictions()
	{
		bool num = HasAnyGaitRestriction() || GaitRestrictionLockActive;
		MechanismDisableRunActive = false;
		DisableWalkActive = false;
		DisableRunActive = false;
		LastDisableGaitIsDisableRun = null;
		if (num)
		{
			StateComp?.MarkWalkOrRun(SavedIsWalkBeforeGaitRestriction, showUi: false, false);
		}
		GaitRestrictionLockActive = false;
		SavedIsWalkBeforeGaitRestriction = false;
	}

	private void OnDisableGaitTagChanged(int tagId, bool tagExist)
	{
		bool flag = tagId == GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.功能开关.禁用奔跑"];
		if (tagExist)
		{
			SaveWalkModeBeforeFirstGaitRestriction();
			if (flag)
			{
				DisableRunActive = true;
			}
			else
			{
				DisableWalkActive = true;
			}
			LastDisableGaitIsDisableRun = flag;
		}
		else
		{
			if (flag)
			{
				DisableRunActive = false;
			}
			else
			{
				DisableWalkActive = false;
			}
			if (LastDisableGaitIsDisableRun == flag)
			{
				if (DisableRunActive)
				{
					LastDisableGaitIsDisableRun = true;
				}
				else if (DisableWalkActive)
				{
					LastDisableGaitIsDisableRun = false;
				}
				else
				{
					LastDisableGaitIsDisableRun = null;
				}
			}
		}
		RefreshGaitRestriction();
	}

	public float TraceJumpGroundZ(Vector endPos)
	{
		CharacterActorComponent actorComp = ActorComp;
		if (actorComp == null)
		{
			return (float)endPos.Z;
		}
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)actorComp.Actor;
		actorTrace.Radius = actorComp.ScaledRadius;
		((UTraceBaseElement)actorTrace).ActorsToIgnore.Empty(true);
		float num = actorComp.ScaledHalfHeight * 2f;
		JumpTmpVec.Set(endPos.X, endPos.Y, endPos.Z);
		GravityUtils.Instance.AddZnInGravityForActor(actorComp, JumpTmpVec, num);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)JumpTmpVec);
		JumpTmpVec.Set(endPos.X, endPos.Y, endPos.Z);
		GravityUtils.Instance.AddZnInGravityForActor(actorComp, JumpTmpVec, 0f - num);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)JumpTmpVec);
		if (TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)actorComp.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "FoxJumpGround", "FoxJumpGround") && ((UTraceBaseElement)actorTrace).HitResult.bBlockingHit && !((UTraceBaseElement)actorTrace).HitResult.bStartPenetrating)
		{
			TraceElementCommon.Instance.GetImpactPoint(((UTraceBaseElement)actorTrace).HitResult, 0, (IVector)(object)JumpTmpVec);
			return (float)JumpTmpVec.Z;
		}
		Log instance = Log.Instance;
		(string, object) reference = ("endPos", $"{Math.Round(endPos.X)},{Math.Round(endPos.Y)},{Math.Round(endPos.Z)}");
		instance.Warn((ELogModule)29, (ELogAuthor)43, "[FoxJump] TraceGroundZ failed, no ground detected", new ReadOnlySpan<(string, object)>(in reference));
		return (float)endPos.Z;
	}

	public void PrepareJumpMovement()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent actorComp = ActorComp;
		BaseMoveComponent baseMoveComponent = actorComp?.MoveComp;
		UCharacterMovementComponent val = baseMoveComponent?.CharacterMovement;
		if (actorComp == null || baseMoveComponent == null || (val != null && val.GravityScale == 0f))
		{
			return;
		}
		((ACharacter)actorComp.Actor).SetAnimRootMotionTranslationScale(0f);
		if (val != null)
		{
			JumpSavedGravityScale = val.GravityScale;
			val.GravityScale = 0f;
			if (val.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1) || val.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)2))
			{
				val.SetMovementMode((EMovementMode)3, (byte)0);
			}
		}
	}

	public void RestoreJumpMovement()
	{
		CharacterActorComponent actorComp = ActorComp;
		BaseMoveComponent baseMoveComponent = actorComp?.MoveComp;
		if (actorComp != null && baseMoveComponent != null)
		{
			((ACharacter)actorComp.Actor).SetAnimRootMotionTranslationScale(1f);
			UCharacterMovementComponent characterMovement = baseMoveComponent.CharacterMovement;
			if (characterMovement != null)
			{
				characterMovement.GravityScale = JumpSavedGravityScale;
			}
		}
	}

	public void DoJumpLand()
	{
		RestoreJumpMovement();
		ClearJumpTarget();
		BaseMoveComponent baseMoveComponent = ActorComp?.MoveComp;
		if (baseMoveComponent != null)
		{
			UCharacterMovementComponent characterMovement = baseMoveComponent.CharacterMovement;
			if (characterMovement != null)
			{
				characterMovement.SetMovementMode((EMovementMode)1, (byte)0);
			}
		}
	}

	public void SetPushBoxData(int entityId, int splineEntityId, int collisionRadius, string eventName)
	{
		CodeFunctionAnimalFoxPushBox? pushBoxCodeFunction = PushBoxCodeFunction;
		if (pushBoxCodeFunction != null && pushBoxCodeFunction.IsInPushInteraction)
		{
			if (PushBoxEntityId != entityId || PushBoxSplineEntityId != splineEntityId)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("currentEntityId", PushBoxEntityId);
				buffer[1] = ("currentSplineEntityId", PushBoxSplineEntityId);
				buffer[2] = ("newEntityId", entityId);
				buffer[3] = ("newSplineEntityId", splineEntityId);
				instance.Warn((ELogModule)29, (ELogAuthor)43, "[FoxPushBox] 交互进行中，拒绝覆盖当前请求", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		else
		{
			PushBoxEntityId = entityId;
			PushBoxSplineEntityId = splineEntityId;
			PushBoxCollisionRadius = collisionRadius;
			SendEntityEventOnSplineFinish = eventName;
			PushBoxRequestVersion++;
			BaseTagComponent? tagComp = TagComp;
			if (tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.推箱子"]))
			{
				TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.推箱子"]);
			}
		}
	}

	public void SetPickUpData(int id, bool keepMouthClosed = true)
	{
		PickUpItemId = id;
		if (PickUpItemId != 0)
		{
			FoxPickUpAnimNotify?.RequestPickUp(PickUpItemId, keepMouthClosed);
		}
	}

	public void SetJumpTarget(IVector vec)
	{
		JumpTarget.DeepCopy(vec);
		HasJumpTarget = true;
	}

	public void ClearJumpTarget()
	{
		JumpTarget.Reset();
		HasJumpTarget = false;
	}

	public int SetTemporaryJumpTarget(double x, double y, double z)
	{
		TemporaryJumpTarget.Set(x, y, z);
		HasTemporaryJumpTarget = true;
		return ++TemporaryJumpTargetVersion;
	}

	public bool TryGetJumpTarget(Vector outTarget)
	{
		if (HasTemporaryJumpTarget)
		{
			outTarget.Set(TemporaryJumpTarget.X, TemporaryJumpTarget.Y, TemporaryJumpTarget.Z);
			ClearTemporaryJumpTarget();
			return true;
		}
		if (!HasEdgeJumpTarget)
		{
			return false;
		}
		outTarget.Set(EdgeLandingPoint.X, EdgeLandingPoint.Y, EdgeLandingPoint.Z);
		return true;
	}

	public void ClearTemporaryJumpTarget(int? version = null)
	{
		if (!version.HasValue || version == TemporaryJumpTargetVersion)
		{
			TemporaryJumpTarget.Reset();
			HasTemporaryJumpTarget = false;
		}
	}

	public void ClearPushBoxData()
	{
		PushBoxEntityId = 0;
		PushBoxSplineEntityId = 0;
		PushBoxCollisionRadius = 0;
		SendEntityEventOnSplineFinish = "";
		if (ReversePushSplineEntityId == 0 && ReversePushSeqEntityId == 0 && string.IsNullOrEmpty(ReversePushSliderTag))
		{
			TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.推箱子"]);
		}
	}

	public void SetReversePushData(int splineEntityId, int seqEntityId, string sliderTag, float radius)
	{
		ReversePushSplineEntityId = splineEntityId;
		ReversePushSeqEntityId = seqEntityId;
		ReversePushSliderTag = sliderTag;
		ReversePushRadius = radius;
		ReversePushRequestVersion++;
		BaseTagComponent? tagComp = TagComp;
		if (tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.推箱子"]))
		{
			TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.推箱子"]);
		}
	}

	public void ClearReversePushData()
	{
		ReversePushSplineEntityId = 0;
		ReversePushSeqEntityId = 0;
		ReversePushSliderTag = "";
		ReversePushRadius = 0f;
		if (PushBoxEntityId == 0 && PushBoxSplineEntityId == 0)
		{
			TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.推箱子"]);
		}
	}

	public void ClearPickUpData()
	{
		PickUpItemId = 0;
		FoxPickUpAnimNotify?.RequestPutDown();
	}

	private void RefreshMovementStateTagCallback(int tagId, bool tagExist)
	{
		RefreshMovementState();
	}

	private void RegisterTagListeners()
	{
		TurnTagListener = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.转身中"], RefreshMovementStateTagCallback);
		PushBoxTagListener = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.推箱子"], RefreshMovementStateTagCallback);
		WalkSpeedTagListener = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.慢走"], RefreshMovementStateTagCallback);
		RunSpeedTagListener = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.慢跑"], RefreshMovementStateTagCallback);
		SprintSpeedTagListener = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.快跑"], RefreshMovementStateTagCallback);
		DisableWalkTagListener = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.功能开关.禁用行走"], OnDisableGaitTagChanged);
		DisableRunTagListener = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.功能开关.禁用奔跑"], OnDisableGaitTagChanged);
		DisableEdgeProtectionTagListener = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.功能开关.禁用边缘保护"], OnDisableEdgeProtectionTagChanged);
	}

	private void UnregisterTagListeners()
	{
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.转身中"], RefreshMovementStateTagCallback);
		TurnTagListener?.EndTask();
		TurnTagListener = null;
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.推箱子"], RefreshMovementStateTagCallback);
		PushBoxTagListener?.EndTask();
		PushBoxTagListener = null;
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.慢走"], RefreshMovementStateTagCallback);
		WalkSpeedTagListener?.EndTask();
		WalkSpeedTagListener = null;
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.慢跑"], RefreshMovementStateTagCallback);
		RunSpeedTagListener?.EndTask();
		RunSpeedTagListener = null;
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.快跑"], RefreshMovementStateTagCallback);
		SprintSpeedTagListener?.EndTask();
		SprintSpeedTagListener = null;
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.功能开关.禁用行走"], OnDisableGaitTagChanged);
		DisableWalkTagListener?.EndTask();
		DisableWalkTagListener = null;
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.功能开关.禁用奔跑"], OnDisableGaitTagChanged);
		DisableRunTagListener?.EndTask();
		DisableRunTagListener = null;
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.功能开关.禁用边缘保护"], OnDisableEdgeProtectionTagChanged);
		DisableEdgeProtectionTagListener?.EndTask();
		DisableEdgeProtectionTagListener = null;
	}
}
