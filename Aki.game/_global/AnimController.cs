using System;
using System.Collections.Generic;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using CSharpScript.Game.NewWorld.Character.Role.Component;
using UnrealEngine;

[TickController(0)]
public class AnimController : ControllerBase
{
	public HashSet<int> ForceDisableAnimOptimizationCache = new HashSet<int>();

	private Dictionary<int, SeatMorphRuntimeStruct> SeatMorphRuntimeMap = new Dictionary<int, SeatMorphRuntimeStruct>();

	private List<int> DeleteArray = new List<int>();

	private static AnimController? _Instance;

	public static AnimController Instance => _Instance;

	protected override bool OnInit()
	{
		Log.Instance.Info((ELogModule)145, (ELogAuthor)25, "AnimController.OnInit", default(ReadOnlySpan<(string, object)>));
		FUpdateAnimInfoDelegate val = DelegateUtils.ToManualReleaseDelegate<FUpdateAnimInfoDelegate>((Delegate)new Action<int>(UpdateAnimInfo));
		FUpdateAnimInfoDelegate val2 = DelegateUtils.ToManualReleaseDelegate<FUpdateAnimInfoDelegate>((Delegate)new Action<int>(UpdateMonsterAnimInfo));
		FUpdateAnimInfoDelegate val3 = DelegateUtils.ToManualReleaseDelegate<FUpdateAnimInfoDelegate>((Delegate)new Action<int>(UpdateNpcAnimInfo));
		UKuroAnimJsSubsystemProxy.RegisterUpdateAnimInfoCsFunction((UGameInstance)(object)GlobalData.GameInstance, val);
		UKuroAnimJsSubsystemProxy.RegisterUpdateMonsterInfoCsFunction((UGameInstance)(object)GlobalData.GameInstance, val2);
		UKuroAnimJsSubsystemProxy.RegisterUpdateNpcInfoCsFunction((UGameInstance)(object)GlobalData.GameInstance, val3);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "p.KuroHumanIK.CVarExtendClimbTraceRadius 0", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "a.EnableSoftAnimAssetRelease 1", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "a.EnableKuroPredictMotion 0", (APlayerController)null);
		UeTickManageDefine.MovementPredictMode = false;
		return true;
	}

	protected override bool OnClear()
	{
		Log.Instance.Info((ELogModule)145, (ELogAuthor)25, "AnimController.OnClear", default(ReadOnlySpan<(string, object)>));
		UKuroAnimJsSubsystemProxy.UnregisterUpdateAnimInfoFunction((UGameInstance)(object)GlobalData.GameInstance);
		return true;
	}

	protected override void OnTick(float delta)
	{
		DeleteArray.Clear();
		foreach (KeyValuePair<int, SeatMorphRuntimeStruct> item in SeatMorphRuntimeMap)
		{
			if (item.Value.Update(delta))
			{
				DeleteArray.Add(item.Key);
			}
		}
		foreach (int item2 in DeleteArray)
		{
			SeatMorphRuntimeMap.Remove(item2);
		}
	}

	public void SetSeatMorph(Entity seatEntity, int charEntityId, double seatMorphValue)
	{
		if (!SeatMorphRuntimeMap.TryGetValue(((ObjectBase)seatEntity).Id, out SeatMorphRuntimeStruct value))
		{
			value = new SeatMorphRuntimeStruct(seatEntity, charEntityId);
			SeatMorphRuntimeMap.Add(((ObjectBase)seatEntity).Id, value);
		}
		value.TrySetTargetSeatMorph(charEntityId, seatMorphValue);
	}

	public void CacheForceDisableAnimOptimization(int pbDataId)
	{
		Instance.ForceDisableAnimOptimizationCache.Add(pbDataId);
	}

	public bool ConsumeForceDisableAnimOptimization(int pbDataId)
	{
		return Instance.ForceDisableAnimOptimizationCache.Remove(pbDataId);
	}

	public void ClearForceDisableAnimOptimizationCache()
	{
		Instance.ForceDisableAnimOptimizationCache.Clear();
	}

	public void RegisterUpdateAnimInfoEntity(int entityId)
	{
		UKuroAnimJsSubsystemProxy.RegisterEntity((UGameInstance)(object)GlobalData.GameInstance, entityId);
	}

	public void UnregisterUpdateAnimInfoEntity(int entityId)
	{
		UKuroAnimJsSubsystemProxy.UnregisterEntity((UGameInstance)(object)GlobalData.GameInstance, entityId);
	}

	public void UpdateAnimInfo(int entityId)
	{
		UpdateAnimInfoMove(entityId);
		UpdateAnimInfoMeshAnim(entityId);
		UpdateAnimInfoHit(entityId);
		UpdateAnimInfoUnifiedState(entityId);
		UpdateAnimInfoSceneInteract(entityId);
		UpdateAnimInfoHoldingHands(entityId);
		UpdateAnimInfoVehicle(entityId);
	}

	public void UpdateMonsterAnimInfo(int entityId)
	{
		UpdateMonsterAnimInfoHit(entityId);
		UpdateMonsterAnimInfoMove(entityId);
		UpdateMonsterAnimInfoSkill(entityId);
		UpdateMonsterAnimInfoUnifiedState(entityId);
		UpdateAnimInfoHoldingHands(entityId);
	}

	public void UpdateNpcAnimInfo(int entityId)
	{
		UpdateNpcAnimInfoMove(entityId);
		UpdateNpcAnimInfoUnifiedState(entityId);
	}

	public void UpdateAnimInfoMove(int entityId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		UAnimInstance? mainAnimInstance = component.MainAnimInstance;
		UAbpLogicParams logicParams = ((UKuroAnimInstanceChar)((mainAnimInstance is UKuroAnimInstanceChar) ? mainAnimInstance : null)).LogicParams;
		AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
		CharacterActorComponent component2 = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component2 != null && ((EntityComponent)component2).Valid)
		{
			Vector inputDirectProxy = component2.InputDirectProxy;
			if (!animLogicParamsSetter.InputDirect.Equals(inputDirectProxy, 9.999999747378752E-05))
			{
				animLogicParamsSetter.InputDirect.DeepCopy(inputDirectProxy);
				logicParams.InputDirectRef = inputDirectProxy.ToUeVectorOld();
			}
			Rotator inputRotatorProxy = component2.InputRotatorProxy;
			if (!animLogicParamsSetter.InputRotator.Equals(inputRotatorProxy, 0.0001f))
			{
				animLogicParamsSetter.InputRotator.DeepCopy(inputRotatorProxy);
				logicParams.InputRotatorRef = inputRotatorProxy.ToUeRotator();
				logicParams.bUpdateInputRotatorRef = true;
			}
		}
		BaseMoveComponent component3 = EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId);
		if (component3 != null && ((EntityComponent)component3).Valid)
		{
			Vector acceleration = component3.Acceleration;
			if (!animLogicParamsSetter.Acceleration.Equals(acceleration, 9.999999747378752E-05))
			{
				animLogicParamsSetter.Acceleration.DeepCopy(acceleration);
				logicParams.AccelerationRef = acceleration.ToUeVectorOld();
			}
			bool isMoving = component3.IsMoving;
			if (animLogicParamsSetter.IsMoving != isMoving)
			{
				animLogicParamsSetter.IsMoving = isMoving;
				logicParams.IsMovingRef = isMoving;
			}
			bool hasMoveInput = component3.HasMoveInput;
			if (animLogicParamsSetter.HasMoveInput != hasMoveInput)
			{
				animLogicParamsSetter.HasMoveInput = hasMoveInput;
				logicParams.HasMoveInputRef = hasMoveInput;
			}
			float speed = component3.Speed;
			if (animLogicParamsSetter.Speed != speed)
			{
				animLogicParamsSetter.Speed = speed;
				logicParams.SpeedRef = speed;
			}
			bool isJump = component3.IsJump;
			if (animLogicParamsSetter.IsJump != isJump)
			{
				animLogicParamsSetter.IsJump = isJump;
				logicParams.IsJumpRef = isJump;
			}
			float groundedTimeUe = component3.GroundedTimeUe;
			if (animLogicParamsSetter.GroundedTime != groundedTimeUe)
			{
				animLogicParamsSetter.GroundedTime = groundedTimeUe;
				logicParams.GroundedTimeRef = groundedTimeUe;
			}
			bool isFallingIntoWater = component3.IsFallingIntoWater;
			if (animLogicParamsSetter.IsFallingIntoWater != isFallingIntoWater)
			{
				animLogicParamsSetter.IsFallingIntoWater = isFallingIntoWater;
				logicParams.IsFallingIntoWaterRef = isFallingIntoWater;
			}
			float jumpUpRate = component3.JumpUpRate;
			if (animLogicParamsSetter.JumpUpRate != jumpUpRate)
			{
				animLogicParamsSetter.JumpUpRate = jumpUpRate;
				logicParams.JumpUpRateRef = jumpUpRate;
			}
			bool forceExitStateStop = component3.ForceExitStateStop;
			if (animLogicParamsSetter.ForceExitStateStop != forceExitStateStop)
			{
				animLogicParamsSetter.ForceExitStateStop = forceExitStateStop;
				logicParams.ForceExitStateStopRef = forceExitStateStop;
			}
		}
		CharacterFloatingComponent component4 = EntitySystem.Instance.GetComponent<CharacterFloatingComponent>(entityId);
		if (component4 != null && ((EntityComponent)component4).Valid)
		{
			Vector floatingLocalDirection = component4.FloatingLocalDirection;
			if (!animLogicParamsSetter.FloatingLocalDirection.Equals(floatingLocalDirection, 9.999999747378752E-05))
			{
				animLogicParamsSetter.FloatingLocalDirection.DeepCopy(floatingLocalDirection);
				logicParams.FloatingLocalDirectionRef = floatingLocalDirection.ToUeVectorOld();
			}
			float floatingMoveMix = component4.FloatingMoveMix;
			if (animLogicParamsSetter.FloatingMoveMix != floatingMoveMix)
			{
				animLogicParamsSetter.FloatingMoveMix = floatingMoveMix;
				logicParams.FloatingMoveMixRef = floatingMoveMix;
			}
		}
		CharacterClimbComponent component5 = EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId);
		if (component5 != null && ((EntityComponent)component5).Valid)
		{
			SClimbInfo tsClimbInfo = component5.GetTsClimbInfo();
			if (!animLogicParamsSetter.ClimbInfo.Equals(tsClimbInfo))
			{
				animLogicParamsSetter.ClimbInfo.DeepCopy(tsClimbInfo);
				logicParams.ClimbInfoRef = component5.GetClimbInfoNew();
			}
			SClimbState tsClimbState = component5.GetTsClimbState();
			if (!animLogicParamsSetter.ClimbState.Equals(tsClimbState))
			{
				animLogicParamsSetter.ClimbState.DeepCopy(tsClimbState);
				logicParams.ClimbStateRef = component5.GetClimbStateNew();
			}
			float onWallAngle = component5.GetOnWallAngle();
			if (animLogicParamsSetter.ClimbOnWallAngle != onWallAngle)
			{
				animLogicParamsSetter.ClimbOnWallAngle = onWallAngle;
				logicParams.ClimbOnWallAngleRef = onWallAngle;
			}
		}
		CharacterSwimComponent component6 = EntitySystem.Instance.GetComponent<CharacterSwimComponent>(entityId);
		if (component6 != null && ((EntityComponent)component6).Valid)
		{
			float sprintSwimOffset = component6.SprintSwimOffset;
			if (animLogicParamsSetter.SprintSwimOffset != sprintSwimOffset)
			{
				animLogicParamsSetter.SprintSwimOffset = sprintSwimOffset;
				logicParams.SprintSwimOffsetRef = sprintSwimOffset;
			}
			float sprintSwimOffsetLerpSpeed = component6.SprintSwimOffsetLerpSpeed;
			if (animLogicParamsSetter.SprintSwimOffsetLerpSpeed != sprintSwimOffsetLerpSpeed)
			{
				animLogicParamsSetter.SprintSwimOffsetLerpSpeed = sprintSwimOffsetLerpSpeed;
				logicParams.SprintSwimOffsetLerpSpeedRef = sprintSwimOffsetLerpSpeed;
			}
		}
		CharacterSlideComponent component7 = EntitySystem.Instance.GetComponent<CharacterSlideComponent>(entityId);
		if (component7 != null && ((EntityComponent)component7).Valid)
		{
			Vector slideForward = component7.SlideForward;
			if (!animLogicParamsSetter.SlideForward.Equals(slideForward, 9.999999747378752E-05))
			{
				animLogicParamsSetter.SlideForward.DeepCopy(slideForward);
				logicParams.SlideForwardRef = slideForward.ToUeVectorOld();
			}
			bool slideSwitchThisFrame = component7.SlideSwitchThisFrame;
			if (animLogicParamsSetter.SlideSwitchThisFrame != slideSwitchThisFrame)
			{
				animLogicParamsSetter.SlideSwitchThisFrame = slideSwitchThisFrame;
				logicParams.SlideSwitchThisFrameRef = slideSwitchThisFrame;
			}
			bool standMode = component7.StandMode;
			if (animLogicParamsSetter.SlideStandMode != standMode)
			{
				animLogicParamsSetter.SlideStandMode = standMode;
				logicParams.SlideStandModeRef = standMode;
			}
		}
		CharacterSplineMoveComponent component8 = EntitySystem.Instance.GetComponent<CharacterSplineMoveComponent>(entityId);
		if (component8 != null && ((EntityComponent)component8).Valid)
		{
			bool active = ((EntityComponent)component8).Active;
			if (animLogicParamsSetter.IsInSplineMove != active)
			{
				animLogicParamsSetter.IsInSplineMove = active;
				logicParams.bIsInSplineMove = active;
			}
		}
		RoleSceneInteractComponent component9 = EntitySystem.Instance.GetComponent<RoleSceneInteractComponent>(entityId);
		if (component9 != null && ((EntityComponent)component9).Valid)
		{
			Vector currentTargetLocation = component9.GetCurrentTargetLocation();
			if (!animLogicParamsSetter.HookTargetLocation.Equals(currentTargetLocation, 9.999999747378752E-05))
			{
				animLogicParamsSetter.HookTargetLocation.DeepCopy(currentTargetLocation);
				logicParams.HookTargetLocation = currentTargetLocation.ToUeVectorOld();
			}
		}
		CharacterRailSlideComponent component10 = EntitySystem.Instance.GetComponent<CharacterRailSlideComponent>(entityId);
		if (component10 != null && ((EntityComponent)component10).Valid)
		{
			bool flag = component10.IsRailSlideState();
			if (animLogicParamsSetter.IsRailSlideMove != flag)
			{
				animLogicParamsSetter.IsRailSlideMove = flag;
				logicParams.bIsRailSlideMove = flag;
			}
			bool flag2 = component10.IsRailSlideAirState();
			if (animLogicParamsSetter.IsAirRailSlideMove != flag2)
			{
				animLogicParamsSetter.IsAirRailSlideMove = flag2;
				logicParams.bIsAirRailSlideMove = flag2;
			}
			ERailSlideJumpType railSlideAirType = component10.GetRailSlideAirType();
			if (animLogicParamsSetter.RailSlideJumpType != railSlideAirType)
			{
				animLogicParamsSetter.RailSlideJumpType = railSlideAirType;
				logicParams.RailSlideJumpType = railSlideAirType;
			}
			ERailSlideAnimType railSlideAnimType = component10.GetRailSlideAnimType();
			if (animLogicParamsSetter.RailSlideAnimType != railSlideAnimType)
			{
				animLogicParamsSetter.RailSlideAnimType = railSlideAnimType;
				logicParams.RailSlideAnimType = railSlideAnimType;
			}
			bool flag3 = component10.IsRailSlideLandAnim();
			if (animLogicParamsSetter.UseLandAnimation != flag3)
			{
				animLogicParamsSetter.UseLandAnimation = flag3;
				logicParams.bUseLandAnimation = flag3;
			}
		}
	}

	public void UpdateAnimInfoMeshAnim(int entityId)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		UAnimInstance? mainAnimInstance = component.MainAnimInstance;
		UAbpLogicParams logicParams = ((UKuroAnimInstanceChar)((mainAnimInstance is UKuroAnimInstanceChar) ? mainAnimInstance : null)).LogicParams;
		AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
		float battleIdleEndTime = component.BattleIdleEndTime;
		if (animLogicParamsSetter.BattleIdleTime != battleIdleEndTime)
		{
			animLogicParamsSetter.BattleIdleTime = battleIdleEndTime;
			logicParams.BattleIdleTimeRef = battleIdleEndTime;
		}
		float degMovementSlope = component.DegMovementSlope;
		if (animLogicParamsSetter.DegMovementSlope != degMovementSlope)
		{
			animLogicParamsSetter.DegMovementSlope = degMovementSlope;
			logicParams.DegMovementSlopeRef = degMovementSlope;
		}
		Vector sightDirectForLogicParams = component.GetSightDirectForLogicParams(out var isSelfieSightActive);
		if (isSelfieSightActive || !animLogicParamsSetter.SightDirect.Equals(sightDirectForLogicParams, 9.999999747378752E-05))
		{
			animLogicParamsSetter.SightDirect.DeepCopy(sightDirectForLogicParams);
			logicParams.SightDirectRef = sightDirectForLogicParams.ToUeVectorOld();
		}
		bool disableBlink = component.DisableBlink;
		if (animLogicParamsSetter.DisableBlink != disableBlink)
		{
			animLogicParamsSetter.DisableBlink = disableBlink;
			logicParams.bDisableBlink = disableBlink;
		}
		bool ignoreMontageBlinkCurve = component.IgnoreMontageBlinkCurve;
		if (animLogicParamsSetter.IgnoreMontageBlinkCurve != ignoreMontageBlinkCurve)
		{
			animLogicParamsSetter.IgnoreMontageBlinkCurve = ignoreMontageBlinkCurve;
			logicParams.bIgnoreMontageBlinkCurve = ignoreMontageBlinkCurve;
		}
		CharacterPhysicsAssetComponent component2 = EntitySystem.Instance.GetComponent<CharacterPhysicsAssetComponent>(entityId);
		if (component2 != null)
		{
			bool ragRollQuitState = component2.GetRagRollQuitState();
			if (animLogicParamsSetter.RagQuitState != ragRollQuitState)
			{
				animLogicParamsSetter.RagQuitState = ragRollQuitState;
				logicParams.RagQuitStateRef = ragRollQuitState;
			}
		}
	}

	public void UpdateAnimInfoHit(int entityId)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		CharacterHitComponent component2 = EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId);
		if (component2 != null)
		{
			UAnimInstance? mainAnimInstance = component.MainAnimInstance;
			UAbpLogicParams logicParams = ((UKuroAnimInstanceChar)((mainAnimInstance is UKuroAnimInstanceChar) ? mainAnimInstance : null)).LogicParams;
			AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
			bool enterFkAndReset = component2.GetEnterFkAndReset();
			if (animLogicParamsSetter.EnterFk != enterFkAndReset)
			{
				animLogicParamsSetter.EnterFk = enterFkAndReset;
				logicParams.EnterFkRef = enterFkAndReset;
			}
			if (enterFkAndReset)
			{
				logicParams.HitInfo = component2.GetFbHitInfo();
			}
			Vector beHitDirect = component2.BeHitDirect;
			if (!animLogicParamsSetter.BeHitDirect.Equals(beHitDirect, 9.999999747378752E-05))
			{
				animLogicParamsSetter.BeHitDirect.DeepCopy(beHitDirect);
				logicParams.BeHitDirectRef = beHitDirect.ToUeVectorOld();
			}
			beHitDirect = component2.BeHitLocation;
			if (!animLogicParamsSetter.BeHitLocation.Equals(beHitDirect, 9.999999747378752E-05))
			{
				animLogicParamsSetter.BeHitLocation.DeepCopy(beHitDirect);
				logicParams.BeHitLocationRef = beHitDirect.ToUeVectorOld();
			}
			Nullable beHitSocketName = component2.BeHitSocketName;
			if (animLogicParamsSetter.BeHitSocketName != beHitSocketName.Value)
			{
				animLogicParamsSetter.BeHitSocketName = beHitSocketName.Value;
				logicParams.BeHitSocketNameRef = beHitSocketName.Value;
			}
		}
	}

	public void UpdateAnimInfoUnifiedState(int entityId)
	{
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		CharacterUnifiedStateComponent component2 = EntitySystem.Instance.GetComponent<CharacterUnifiedStateComponent>(entityId);
		if (component2 == null)
		{
			return;
		}
		UAnimInstance? mainAnimInstance = component.MainAnimInstance;
		UAbpLogicParams logicParams = ((UKuroAnimInstanceChar)((mainAnimInstance is UKuroAnimInstanceChar) ? mainAnimInstance : null)).LogicParams;
		AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
		ECharMoveState moveState = component2.MoveState;
		if (animLogicParamsSetter.CharMoveState != moveState)
		{
			animLogicParamsSetter.CharMoveState = moveState;
			logicParams.CharMoveStateRef = (ECharMoveStateType)(byte)moveState;
		}
		ECharPositionState positionState = component2.PositionState;
		if (animLogicParamsSetter.CharPositionState != positionState)
		{
			animLogicParamsSetter.CharPositionState = positionState;
			logicParams.CharPositionStateRef = (ECharPositionStateType)(byte)positionState;
		}
		ECharDirectionState directionState = component2.DirectionState;
		if (animLogicParamsSetter.CharCameraState != directionState)
		{
			animLogicParamsSetter.CharCameraState = directionState;
			logicParams.CharCameraStateRef = (ECharViewDirectionStateType)(byte)directionState;
		}
		CharacterSkillComponent component3 = EntitySystem.Instance.GetComponent<CharacterSkillComponent>(entityId);
		if (component3 != null && animLogicParamsSetter.SkillTarget != (component3.SkillTarget?.Id ?? 0))
		{
			animLogicParamsSetter.SkillTarget = component3.SkillTarget?.Id ?? 0;
			EntityHandle? skillTarget = component3.SkillTarget;
			object skillTarget2;
			if (skillTarget == null)
			{
				skillTarget2 = null;
			}
			else
			{
				WorldEntity? entity = skillTarget.Entity;
				skillTarget2 = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseActorComponent>()?.Owner);
			}
			logicParams.SkillTarget = (AActor)skillTarget2;
		}
		float lastActivateSkillTime = component3.LastActivateSkillTime;
		if (animLogicParamsSetter.LastActiveSkillTime != (double)lastActivateSkillTime)
		{
			animLogicParamsSetter.LastActiveSkillTime = lastActivateSkillTime;
			logicParams.LastActiveSkillTime = lastActivateSkillTime;
		}
		BasePerformComponent component4 = EntitySystem.Instance.GetComponent<BasePerformComponent>(entityId);
		BaseActorComponent component5 = EntitySystem.Instance.GetComponent<BaseActorComponent>(entityId);
		bool flag = PlotModel.Instance.IsInInteraction || (component4 != null && component4.IsInPlot) || (component5 != null && component5.IsRoleAndCtrlByMe && PlotModel.Instance.PlotConfig.DisableInput);
		if (animLogicParamsSetter.IsInPerformingPlot != flag)
		{
			animLogicParamsSetter.IsInPerformingPlot = flag;
			logicParams.bIsInPerformingPlot = flag;
		}
		bool flag2 = component5 != null && component5.GetSequenceBinding() && (PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelA || PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelB);
		if (animLogicParamsSetter.IsInSequence != flag2)
		{
			animLogicParamsSetter.IsInSequence = flag2;
			logicParams.bIsInSequence = flag2;
		}
		TeleportModel instance = TeleportModel.Instance;
		bool flag3 = (instance != null && instance.IsTeleport) || (GameModeModel.Instance?.Loading ?? false);
		bool flag4 = UiCameraModel.Instance.IsDisablePlayer() | flag3;
		if (animLogicParamsSetter.IsInUiCamera != flag4)
		{
			animLogicParamsSetter.IsInUiCamera = flag4;
			logicParams.bIsInUiCamera = flag4;
		}
	}

	public void UpdateAnimInfoSceneInteract(int entityId)
	{
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		CharacterActionComponent component2 = EntitySystem.Instance.GetComponent<CharacterActionComponent>(entityId);
		if (component2 != null)
		{
			UAnimInstance? mainAnimInstance = component.MainAnimInstance;
			UAbpLogicParams logicParams = ((UKuroAnimInstanceChar)((mainAnimInstance is UKuroAnimInstanceChar) ? mainAnimInstance : null)).LogicParams;
			AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
			bool sitDownState = component2.GetSitDownState();
			if (animLogicParamsSetter.SitDown != sitDownState)
			{
				animLogicParamsSetter.SitDown = sitDownState;
				logicParams.bSitDown = sitDownState;
			}
			int sitDownTypeIndex = component2.SitDownTypeIndex;
			if (animLogicParamsSetter.SitDownType != sitDownTypeIndex)
			{
				animLogicParamsSetter.SitDownType = sitDownTypeIndex;
				logicParams.SitDownType = sitDownTypeIndex;
			}
			int enterSitDownIndex = component2.EnterSitDownIndex;
			if (animLogicParamsSetter.SitDownDirect != enterSitDownIndex)
			{
				animLogicParamsSetter.SitDownDirect = enterSitDownIndex;
				logicParams.SitDownDirect = enterSitDownIndex;
			}
			int leaveSitDownIndex = component2.LeaveSitDownIndex;
			if (animLogicParamsSetter.StandUpDirect != leaveSitDownIndex)
			{
				animLogicParamsSetter.StandUpDirect = leaveSitDownIndex;
				logicParams.StandUpDirect = leaveSitDownIndex;
			}
		}
	}

	public void UpdateAnimInfoVehicle(int entityId)
	{
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		CharacterDriveVehicleComponent component2 = EntitySystem.Instance.GetComponent<CharacterDriveVehicleComponent>(entityId);
		if (!(EntityComponent)(object)component2)
		{
			return;
		}
		UAnimInstance? mainAnimInstance = component.MainAnimInstance;
		UAbpLogicParams logicParams = ((UKuroAnimInstanceChar)((mainAnimInstance is UKuroAnimInstanceChar) ? mainAnimInstance : null)).LogicParams;
		AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
		bool isDriver = component2.IsDriver;
		if (animLogicParamsSetter.IsDriver != isDriver)
		{
			animLogicParamsSetter.IsDriver = isDriver;
			logicParams.IsDriver = isDriver;
		}
		bool isOnVehicle = component2.IsOnVehicle;
		if (animLogicParamsSetter.IsOnVehicle != isOnVehicle)
		{
			animLogicParamsSetter.IsOnVehicle = isOnVehicle;
			logicParams.IsOnVehicle = isOnVehicle;
		}
		bool isOnVehicleWithOther = component2.IsOnVehicleWithOther;
		if (animLogicParamsSetter.IsOnVehicleWithOther != isOnVehicleWithOther)
		{
			animLogicParamsSetter.IsOnVehicleWithOther = isOnVehicleWithOther;
			logicParams.IsOnVehicleWithOther = isOnVehicleWithOther;
		}
		EVehicleTypeInt vehicleTypeInt = component2.VehicleTypeInt;
		if (animLogicParamsSetter.VehicleType != (int)vehicleTypeInt)
		{
			animLogicParamsSetter.VehicleType = (int)vehicleTypeInt;
			logicParams.VehicleType = (int)vehicleTypeInt;
		}
		bool isLeavingVehicle = component2.IsLeavingVehicle;
		if (animLogicParamsSetter.IsLeavingVehicle != isLeavingVehicle)
		{
			animLogicParamsSetter.IsLeavingVehicle = isLeavingVehicle;
			logicParams.IsLeavingVehicle = isLeavingVehicle;
		}
		Entity? vehicleEntity = component2.VehicleEntity;
		GongduolaPerformComponent gongduolaPerformComponent = ((vehicleEntity != null) ? vehicleEntity.GetComponent<GongduolaPerformComponent>() : null);
		if (gongduolaPerformComponent != null)
		{
			if (animLogicParamsSetter.IsVehicleImpact != gongduolaPerformComponent.IsBeingImpacted)
			{
				animLogicParamsSetter.IsVehicleImpact = gongduolaPerformComponent.IsBeingImpacted;
				logicParams.IsVehicleImpact = gongduolaPerformComponent.IsBeingImpacted;
			}
			if (animLogicParamsSetter.VehicleCollisionAngle != gongduolaPerformComponent.CollisionDirection)
			{
				animLogicParamsSetter.VehicleCollisionAngle = gongduolaPerformComponent.CollisionDirection;
				logicParams.VehicleCollisionAngle = gongduolaPerformComponent.CollisionDirection;
			}
			if (animLogicParamsSetter.VehicleCollisionStrength != gongduolaPerformComponent.CollisionStrength)
			{
				animLogicParamsSetter.VehicleCollisionStrength = gongduolaPerformComponent.CollisionStrength;
				logicParams.VehicleCollisionStrength = gongduolaPerformComponent.CollisionStrength;
			}
		}
		if (component2.SeatReletiveTrans != null)
		{
			float num = 0f - component2.SeatReletiveTrans.GetRotation().Rotator((Rotator)null).Yaw;
			if (animLogicParamsSetter.YawInPassengerCoordinate != num)
			{
				animLogicParamsSetter.YawInPassengerCoordinate = num;
				logicParams.YawInPassengerCoordinate = num;
			}
		}
		Entity? vehicleEntity2 = component2.VehicleEntity;
		if (((vehicleEntity2 != null) ? vehicleEntity2.GetComponent<VehicleActorComponent>() : null) == null)
		{
			return;
		}
		Entity? vehicleEntity3 = component2.VehicleEntity;
		if (((vehicleEntity3 != null) ? vehicleEntity3.GetComponent<BaseVehiclePerformComponent>() : null) != null)
		{
			Vector commonTempVector = MathUtils.Instance.CommonTempVector;
			commonTempVector.Reset();
			gongduolaPerformComponent?.GetVehicleVelocity(commonTempVector);
			if (!animLogicParamsSetter.VehicleVelocity.Equals(commonTempVector, 9.999999747378752E-05))
			{
				animLogicParamsSetter.VehicleVelocity.DeepCopy(commonTempVector);
				logicParams.VehicleVelocity = commonTempVector.ToUeVectorOld();
			}
		}
	}

	public void UpdateAnimInfoHoldingHands(int entityId)
	{
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		UAnimInstance? mainAnimInstance = component.MainAnimInstance;
		UAbpLogicParams logicParams = ((UKuroAnimInstanceChar)((mainAnimInstance is UKuroAnimInstanceChar) ? mainAnimInstance : null)).LogicParams;
		AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
		IkTarget ikTarget = null;
		IkTarget ikTarget2 = null;
		FIKTarget val = null;
		FIKTarget val2 = null;
		CharacterDriveVehicleComponent component2 = EntitySystem.Instance.GetComponent<CharacterDriveVehicleComponent>(entityId);
		if (component2 != null)
		{
			(ikTarget2, ikTarget) = component2.GetHandIkTarget();
			(val2, val) = component2.GetHandIkTargetUe();
		}
		CharacterHoldingHandsComponent component3 = EntitySystem.Instance.GetComponent<CharacterHoldingHandsComponent>(entityId);
		if (component3 != null)
		{
			if (ikTarget == null)
			{
				ikTarget = component3.GetHandIkTarget(EHandType.Left);
				val = component3.GetHandIkTargetUe(EHandType.Left);
			}
			if (ikTarget2 == null)
			{
				ikTarget2 = component3.GetHandIkTarget(EHandType.Right);
				val2 = component3.GetHandIkTargetUe(EHandType.Right);
			}
		}
		if (!animLogicParamsSetter.LeftHandIkTarget.Equals(ikTarget))
		{
			animLogicParamsSetter.LeftHandIkTarget.DeepCopy(ikTarget);
			FIKTarget val3 = val;
			if ((UnrealScriptStructProxy)(object)val3 != (UnrealScriptStructProxy)null)
			{
				logicParams.LeftHandIKTargetCS = val3;
			}
			else
			{
				logicParams.LeftHandIKTargetCS.Alpha = 0f;
			}
		}
		if (!animLogicParamsSetter.RightHandIkTarget.Equals(ikTarget2))
		{
			animLogicParamsSetter.RightHandIkTarget.DeepCopy(ikTarget2);
			FIKTarget val4 = val2;
			if ((UnrealScriptStructProxy)(object)val4 != (UnrealScriptStructProxy)null)
			{
				logicParams.RightHandIKTargetCS = val4;
			}
			else
			{
				logicParams.RightHandIKTargetCS.Alpha = 0f;
			}
		}
	}

	public void UpdateMonsterAnimInfoMove(int entityId)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		UAnimInstance? mainAnimInstance = component.MainAnimInstance;
		UAbpLogicParams logicParams = ((UKuroAnimInstanceChar)((mainAnimInstance is UKuroAnimInstanceChar) ? mainAnimInstance : null)).LogicParams;
		AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
		CharacterActorComponent component2 = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component2 != null && ((EntityComponent)component2).Valid)
		{
			Vector inputDirectProxy = component2.InputDirectProxy;
			if (!animLogicParamsSetter.InputDirect.Equals(inputDirectProxy, 9.999999747378752E-05))
			{
				animLogicParamsSetter.InputDirect.DeepCopy(inputDirectProxy);
				logicParams.InputDirectRef = inputDirectProxy.ToUeVectorOld();
			}
		}
		Vector tsSightDirect = component.GetTsSightDirect();
		if (!animLogicParamsSetter.SightDirect.Equals(tsSightDirect, 9.999999747378752E-05))
		{
			animLogicParamsSetter.SightDirect.DeepCopy(tsSightDirect);
			logicParams.SightDirectRef = tsSightDirect.ToUeVectorOld();
		}
	}

	public void UpdateMonsterAnimInfoSkill(int entityId)
	{
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		UAnimInstance? mainAnimInstance = component.MainAnimInstance;
		UAbpLogicParams logicParams = ((UKuroAnimInstanceChar)((mainAnimInstance is UKuroAnimInstanceChar) ? mainAnimInstance : null)).LogicParams;
		AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
		CharacterSkillComponent component2 = EntitySystem.Instance.GetComponent<CharacterSkillComponent>(entityId);
		if (component2 != null && animLogicParamsSetter.SkillTarget != (component2.SkillTarget?.Id ?? 0))
		{
			animLogicParamsSetter.SkillTarget = component2.SkillTarget?.Id ?? 0;
			EntityHandle? skillTarget = component2.SkillTarget;
			object skillTarget2;
			if (skillTarget == null)
			{
				skillTarget2 = null;
			}
			else
			{
				WorldEntity? entity = skillTarget.Entity;
				skillTarget2 = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseActorComponent>()?.Owner);
			}
			logicParams.SkillTarget = (AActor)skillTarget2;
		}
	}

	public void UpdateMonsterAnimInfoHit(int entityId)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		CharacterHitComponent component2 = EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId);
		if (component2 == null)
		{
			return;
		}
		UAnimInstance? mainAnimInstance = component.MainAnimInstance;
		UAbpLogicParams logicParams = ((UKuroAnimInstanceChar)((mainAnimInstance is UKuroAnimInstanceChar) ? mainAnimInstance : null)).LogicParams;
		AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
		bool enterFkAndReset = component2.GetEnterFkAndReset();
		if (animLogicParamsSetter.EnterFk != enterFkAndReset)
		{
			animLogicParamsSetter.EnterFk = enterFkAndReset;
			logicParams.EnterFkRef = enterFkAndReset;
			logicParams.HitInfo = component2.GetFbHitInfo();
		}
		if (component2?.BeHitBones != null && component2 != null && component2.BeHitBones?.Length > 0 && animLogicParamsSetter.BeHitBone != component2.BeHitBones[0])
		{
			animLogicParamsSetter.BeHitBone = component2.BeHitBones[0];
			logicParams.BeHitBoneRef = component2.BeHitBones[0];
		}
		if (enterFkAndReset)
		{
			Vector beHitDirect = component2.BeHitDirect;
			if (!animLogicParamsSetter.BeHitDirect.Equals(beHitDirect, 9.999999747378752E-05))
			{
				animLogicParamsSetter.BeHitDirect.DeepCopy(beHitDirect);
				logicParams.BeHitDirectRef = beHitDirect.ToUeVectorOld();
			}
			beHitDirect = component2.BeHitLocation;
			if (!animLogicParamsSetter.BeHitLocation.Equals(beHitDirect, 9.999999747378752E-05))
			{
				animLogicParamsSetter.BeHitLocation.DeepCopy(beHitDirect);
				logicParams.BeHitLocationRef = beHitDirect.ToUeVectorOld();
			}
		}
		int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(entityId, "HateTarget");
		if (entityIdByEntity.HasValue)
		{
			BaseActorComponent component3 = EntitySystem.Instance.GetComponent<BaseActorComponent>(entityIdByEntity.Value);
			if (animLogicParamsSetter.HateTarget != entityIdByEntity)
			{
				animLogicParamsSetter.HateTarget = entityIdByEntity.Value;
				logicParams.HateTarget = component3?.Owner;
			}
		}
	}

	public void UpdateMonsterAnimInfoUnifiedState(int entityId)
	{
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		BaseUnifiedStateComponent component2 = EntitySystem.Instance.GetComponent<BaseUnifiedStateComponent>(entityId);
		if (component2 != null)
		{
			UAnimInstance? mainAnimInstance = component.MainAnimInstance;
			UAbpLogicParams logicParams = ((UKuroAnimInstanceChar)((mainAnimInstance is UKuroAnimInstanceChar) ? mainAnimInstance : null)).LogicParams;
			AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
			ECharMoveState moveState = component2.MoveState;
			if (animLogicParamsSetter.CharMoveState != moveState)
			{
				animLogicParamsSetter.CharMoveState = moveState;
				logicParams.CharMoveStateRef = (ECharMoveStateType)(byte)moveState;
			}
			ECharPositionState positionState = component2.PositionState;
			if (animLogicParamsSetter.CharPositionState != positionState)
			{
				animLogicParamsSetter.CharPositionState = positionState;
				logicParams.CharPositionStateRef = (ECharPositionStateType)(byte)positionState;
			}
			ECharDirectionState directionState = component2.DirectionState;
			if (animLogicParamsSetter.CharCameraState != directionState)
			{
				animLogicParamsSetter.CharCameraState = directionState;
				logicParams.CharCameraStateRef = (ECharViewDirectionStateType)(byte)directionState;
			}
		}
	}

	public void UpdateNpcAnimInfoMove(int entityId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		UAnimInstance? mainAnimInstance = component.MainAnimInstance;
		UAbpLogicParams logicParams = ((UKuroAnimInstanceChar)((mainAnimInstance is UKuroAnimInstanceChar) ? mainAnimInstance : null)).LogicParams;
		AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
		CharacterActorComponent component2 = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component2 != null && ((EntityComponent)component2).Valid)
		{
			Vector inputDirectProxy = component2.InputDirectProxy;
			if (!animLogicParamsSetter.InputDirect.Equals(inputDirectProxy, 9.999999747378752E-05))
			{
				animLogicParamsSetter.InputDirect.DeepCopy(inputDirectProxy);
				logicParams.InputDirectRef = inputDirectProxy.ToUeVectorOld();
			}
		}
	}

	public void UpdateNpcAnimInfoUnifiedState(int entityId)
	{
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		BaseUnifiedStateComponent component2 = EntitySystem.Instance.GetComponent<BaseUnifiedStateComponent>(entityId);
		if (component2 != null)
		{
			UAnimInstance? mainAnimInstance = component.MainAnimInstance;
			UAbpLogicParams logicParams = ((UKuroAnimInstanceChar)((mainAnimInstance is UKuroAnimInstanceChar) ? mainAnimInstance : null)).LogicParams;
			AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
			ECharMoveState moveState = component2.MoveState;
			if (animLogicParamsSetter.CharMoveState != moveState)
			{
				animLogicParamsSetter.CharMoveState = moveState;
				logicParams.CharMoveStateRef = (ECharMoveStateType)(byte)moveState;
			}
			ECharPositionState positionState = component2.PositionState;
			if (animLogicParamsSetter.CharPositionState != positionState)
			{
				animLogicParamsSetter.CharPositionState = positionState;
				logicParams.CharPositionStateRef = (ECharPositionStateType)(byte)positionState;
			}
			ECharDirectionState directionState = component2.DirectionState;
			if (animLogicParamsSetter.CharCameraState != directionState)
			{
				animLogicParamsSetter.CharCameraState = directionState;
				logicParams.CharCameraStateRef = (ECharViewDirectionStateType)(byte)directionState;
			}
		}
	}

	public static AnimController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new AnimController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AnimController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
