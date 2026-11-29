using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.VehicleStream.StateMachineContainer;
using UnrealEngine;

namespace CSharpScript.Game.Module.VehicleStream.StateMachine.States;

public class RunningState(VehicleSmBlackBoard blackBoard) : VehicleStateBase(EVehicleStateType.Running, blackBoard)
{
	private ERunningSubState SubState;

	private readonly MoveCheckInfo MoveInfo = new MoveCheckInfo();

	private readonly Vector CurrentHeadLocation = Vector.Create();

	private readonly Vector CurrentTailLocation = Vector.Create();

	private readonly Vector CurrentDirection = Vector.Create();

	private readonly Rotator CurrentRotator = Rotator.Create();

	private readonly Vector CurrentTail2Center = Vector.Create();

	private readonly Vector CurrentLocation = Vector.Create();

	private readonly IDistanceAndRoadway TmpDistanceAndRoadway = new DistanceAndRoadway
	{
		Distance = 0f,
		Roadway = null
	};

	private int EngineAudioHandle;

	private int BrakingAudioHandle;

	private bool IsBrakingLoop;

	protected override void OnCreate()
	{
	}

	protected override void OnEnter(EVehicleStateType lastState, string? reason = null)
	{
		BlackBoard.CurrentAcceleratedSpeed = BlackBoard.AcceleratedSpeedConfig;
		SubState = ERunningSubState.Normal;
		if (BlackBoard.EngineAudio != null && EngineAudioHandle == 0)
		{
			EngineAudioHandle = BlackBoard.OpenAudio(BlackBoard.EngineAudio, bLoopAudio: true);
		}
	}

	protected override void OnExit(EVehicleStateType nextState)
	{
		SubState = ERunningSubState.None;
		BlackBoard.StopAudio(BrakingAudioHandle);
		BrakingAudioHandle = 0;
	}

	protected override void OnDestroy()
	{
		BlackBoard.StopAudio(EngineAudioHandle);
		EngineAudioHandle = 0;
	}

	public new void OnEnterPlayerRange()
	{
		if (BlackBoard.EngineAudio != null && EngineAudioHandle == 0)
		{
			EngineAudioHandle = BlackBoard.OpenAudio(BlackBoard.EngineAudio, bLoopAudio: true);
		}
	}

	public new void OnLeavePlayerRange()
	{
		BlackBoard.StopAudio(EngineAudioHandle);
		EngineAudioHandle = 0;
	}

	protected override void OnUpdate(float delta)
	{
		if (UpdateMove(delta))
		{
			UpdateDesireLocationAndRotation();
		}
		SyncKeyPointToServer();
		EVehicleStateType eVehicleStateType = CheckGetNextState();
		if (eVehicleStateType != EVehicleStateType.None)
		{
			BlackBoard.SwitchState(eVehicleStateType, MoveInfo.BeforeMoveCheckResult.ToEnumString());
		}
	}

	protected override EVehicleStateType CheckGetNextState()
	{
		if (BlackBoard.CheckArrivedDestination())
		{
			return EVehicleStateType.Destroy;
		}
		if (BlackBoard.CurrentSpeed <= 0f)
		{
			return EVehicleStateType.Braking;
		}
		return EVehicleStateType.None;
	}

	private bool UpdateMove(float delta)
	{
		CheckUpdateRoadway();
		OnBeforeMove();
		if (BlackBoard.WaitingModelBuffer)
		{
			SubState = ERunningSubState.WaitingModelBuffer;
			return false;
		}
		if (SubState == ERunningSubState.None)
		{
			return false;
		}
		UpdateSpeed(delta);
		if (BlackBoard.CurrentSpeed == 0f)
		{
			return false;
		}
		bool result = UpdateMoveImp(delta);
		PredictedVariableSpeed();
		_ = VehicleStreamModel.Instance.EnableDebug;
		return result;
	}

	private bool CheckUpdateRoadway()
	{
		float num = BlackBoard.CurrentSplineLength - BlackBoard.CurrentRootDistance;
		int num2 = 10;
		if (num > (float)num2)
		{
			return false;
		}
		EnterNextRoadway();
		return true;
	}

	private void OnBeforeMove()
	{
		EMoveCheckResult beforeMoveCheckResult = MoveInfo.BeforeMoveCheckResult;
		MoveInfo.Reset();
		EMoveCheckResult moveCheckResult = BeforeMoveCheck(BlackBoard.CurrentRootDistance);
		DoByBeforeMoveCheckResult(beforeMoveCheckResult, moveCheckResult);
	}

	private void UpdateSpeed(float delta)
	{
		float currentSpeed = (float)MathCommon.Clamp((double)BlackBoard.CurrentSpeed + (double)(BlackBoard.CurrentAcceleratedSpeed * delta) * TimeUtil.Instance.Millisecond, 0.0, (double)BlackBoard.NormalSpeed);
		BlackBoard.CurrentSpeed = currentSpeed;
	}

	private bool UpdateMoveImp(float delta)
	{
		float currentRootDistance = BlackBoard.CurrentRootDistance;
		double num = (double)delta * TimeUtil.Instance.Millisecond * (double)BlackBoard.CurrentSpeed * 100.0;
		float num2 = (float)Math.Min((double)currentRootDistance + num, BlackBoard.CurrentSplineLength);
		MoveInfo.AfterMoveCheckResult = AfterMoveCheck(currentRootDistance, num2);
		float val = num2;
		if (MoveInfo.AfterMoveCheckResult != EMoveCheckResult.None)
		{
			val = MoveInfo.AfterMoveCheckInfo.AfterAdjustDistance;
		}
		BlackBoard.CurrentRootDistance = Math.Min(val, BlackBoard.CurrentSplineLength);
		return currentRootDistance != BlackBoard.CurrentRootDistance;
	}

	private EMoveCheckResult BeforeMoveCheck(float curRootDistance)
	{
		string text = CheckObstruction(curRootDistance, "VehicleStream.Running");
		if (text != EObstructionCheckResult.None.ToEnumString())
		{
			return (EMoveCheckResult)Enum.Parse(typeof(EMoveCheckResult), text);
		}
		if (CheckWillArriveIntersection())
		{
			return EMoveCheckResult.Intersection;
		}
		return EMoveCheckResult.None;
	}

	private bool CheckWillArriveIntersection()
	{
		UKuroRoadway nextRoadway = BlackBoard.NextRoadway;
		if (nextRoadway != null && nextRoadway is UKuroRoadwayIntersection && VehicleStreamModel.Instance.CheckIntersectionRoadwayOccupied(nextRoadway.Id) && (BlackBoard.CurrentSplineLength - BlackBoard.CurrentRootHeadDistance) * 0.01f <= 5f)
		{
			return true;
		}
		return false;
	}

	private void DoByBeforeMoveCheckResult(EMoveCheckResult lastMoveCheckResult, EMoveCheckResult moveCheckResult)
	{
		MoveInfo.BeforeMoveCheckResult = moveCheckResult;
		switch (moveCheckResult)
		{
		case EMoveCheckResult.None:
			SubState = ERunningSubState.Normal;
			BlackBoard.CurrentAcceleratedSpeed = BlackBoard.AcceleratedSpeedConfig;
			if (BrakingAudioHandle != 0 && IsBrakingLoop)
			{
				BlackBoard.StopAudio(BrakingAudioHandle);
			}
			BrakingAudioHandle = 0;
			BlackBoard.BlockTarget = null;
			break;
		case EMoveCheckResult.TraceBlock:
		case EMoveCheckResult.CheckPlayerBlock:
		case EMoveCheckResult.SameRoadwayVehicleBlock:
		case EMoveCheckResult.NextRoadwayVehicleBlock:
		{
			BlackBoard.BlockTarget = ObstructionCheckInfo.HitEntityType;
			SubState = ERunningSubState.BrakingByObstruction;
			MoveInfo.BrakingDistance = Math.Max(ObstructionCheckInfo.HitDistance - ObstructionCheckInfo.DistanceToKeep, 0.1f);
			float val2 = CalculateAcceleratedSpeedByBrakingDistance(MoveInfo.BrakingDistance);
			val2 = Math.Min(val2, -1f);
			if (val2 < BlackBoard.CurrentAcceleratedSpeed)
			{
				BlackBoard.CurrentAcceleratedSpeed = val2;
			}
			break;
		}
		case EMoveCheckResult.Intersection:
			BlackBoard.BlockTarget = null;
			if (SubState != ERunningSubState.BrakingByIntersection)
			{
				SubState = ERunningSubState.BrakingByIntersection;
				float val = (BlackBoard.CurrentSplineLength - BlackBoard.CurrentRootHeadDistance) * 0.01f;
				MoveInfo.BrakingDistance = Math.Max(val, 0.1f);
				BlackBoard.CurrentAcceleratedSpeed = CalculateAcceleratedSpeedByBrakingDistance(MoveInfo.BrakingDistance);
			}
			break;
		}
		if (moveCheckResult != EMoveCheckResult.None)
		{
			PlayBrakingAudio(MoveInfo.BrakingDistance);
		}
		_ = VehicleStreamModel.Instance.EnableDebug;
		bool flag = lastMoveCheckResult == EMoveCheckResult.TraceBlock && moveCheckResult != EMoveCheckResult.TraceBlock;
		bool flag2 = lastMoveCheckResult != EMoveCheckResult.TraceBlock && moveCheckResult == EMoveCheckResult.TraceBlock;
		if (flag2 | flag)
		{
			EventSystem.Instance.EmitWithTarget(BlackBoard.RoadNetworkNavigationComponent, EEventName.VehicleMemberBlockByTraceTarget, flag2);
		}
	}

	private EMoveCheckResult AfterMoveCheck(float beforeMoveRootDistance, float afterMoveRootDistance)
	{
		CheckCrossPlayer(beforeMoveRootDistance, afterMoveRootDistance);
		CheckCrossSameRoadwayVehicle(beforeMoveRootDistance, afterMoveRootDistance);
		CheckCrossNextRoadwayVehicle(beforeMoveRootDistance, afterMoveRootDistance);
		CheckVehicleHeadOverRoadOnWaitIntersection(afterMoveRootDistance);
		return MoveInfo.AfterMoveCheckInfo.Result;
	}

	private void CheckCrossPlayer(float beforeMoveRootDistance, float afterMoveRootDistance)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (!BlackBoard.IsInPlayerRange || BlackBoard.RoadNetworkNavigationComponent.WasRecentlyRenderedOnScreen() || characterActorComponent == null || BlackBoard.BlockTarget == (Nullable)0)
		{
			return;
		}
		UKuroRoadway? currentRoadway = BlackBoard.CurrentRoadway;
		USplineComponent val = ((currentRoadway != null) ? currentRoadway.RoadSpline : null);
		if (val == null)
		{
			return;
		}
		FVectorDouble actorLocation = characterActorComponent.ActorLocation;
		float num = 0f;
		if (ObstructionCheckInfo.PlayerHitDistance == 0f)
		{
			FTransformDouble val2 = val.D_GetTransformAtDistanceAlongSpline(afterMoveRootDistance, (ESplineCoordinateSpace)1, false);
			num = (float)(val2.InverseTransformPosition(ref actorLocation).X - (double)BlackBoard.RootCenterToHead) * 0.01f;
		}
		else
		{
			num = ObstructionCheckInfo.PlayerHitDistance;
		}
		if (!(num <= 0f))
		{
			FTransformDouble val3 = val.D_GetTransformAtDistanceAlongSpline(afterMoveRootDistance, (ESplineCoordinateSpace)1, false);
			if (!((float)(val3.InverseTransformPosition(ref actorLocation).X - (double)BlackBoard.RootCenterToHead) * 0.01f >= 0f))
			{
				float num2 = val.D_FindInputKeyClosestToWorldLocation(ref actorLocation);
				float distanceAlongSplineAtSplineInputKey = val.GetDistanceAlongSplineAtSplineInputKey(num2);
				float num3 = 500f + BlackBoard.RootCenterToHead;
				float afterAdjustDistance = Math.Max(distanceAlongSplineAtSplineInputKey - num3, beforeMoveRootDistance);
				MoveInfo.TryUpdateAdjustDistance(EMoveCheckResult.CrossPlayer, afterAdjustDistance);
			}
		}
	}

	private void CheckCrossSameRoadwayVehicle(float beforeMoveRootDistance, float afterMoveRootDistance)
	{
		UKuroRoadway currentRoadway = BlackBoard.CurrentRoadway;
		if (currentRoadway == null)
		{
			return;
		}
		VehicleStreamModel instance = VehicleStreamModel.Instance;
		HashSet<long> allVehicleInRoadway = instance.GetAllVehicleInRoadway(currentRoadway.Id);
		if (allVehicleInRoadway == null)
		{
			return;
		}
		bool flag = false;
		float num = afterMoveRootDistance;
		foreach (long item in allVehicleInRoadway)
		{
			if (item == BlackBoard.CreatureDataId)
			{
				continue;
			}
			VehicleTeamMember vehicleTeamMember = instance.GetVehicleTeamMember(item);
			if (vehicleTeamMember == null || Math.Abs(vehicleTeamMember.GetRelativeLocation().Y - BlackBoard.RelativeLocationToStart.Y) > (vehicleTeamMember.GetVehicleSize().Y + BlackBoard.VehicleSize.Y) * 0.5)
			{
				continue;
			}
			EPositionRelationship ePositionRelationship = CheckPositionalRelationshipToTarget(beforeMoveRootDistance, vehicleTeamMember.GetCurrentMeshHeadDistance(), vehicleTeamMember.GetCurrentMeshTailDistance());
			bool flag2 = true;
			switch (ePositionRelationship)
			{
			case EPositionRelationship.OverlapBehind:
			{
				flag = true;
				if (beforeMoveRootDistance < num)
				{
					num = beforeMoveRootDistance;
				}
				flag2 = false;
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("SelfCreatureDataId", BlackBoard.CreatureDataId);
				buffer[1] = ("TargetCreatureDataId", BlackBoard.CreatureDataId);
				instance2.Error((ELogModule)309, (ELogAuthor)19, "发现载具重叠", (ReadOnlySpan<(string, object)>)buffer);
				break;
			}
			case EPositionRelationship.CompleteOverlap:
			case EPositionRelationship.OverlapForward:
			case EPositionRelationship.Forward:
				flag2 = false;
				break;
			}
			if (!flag2)
			{
				continue;
			}
			switch (CheckPositionalRelationshipToTarget(afterMoveRootDistance, vehicleTeamMember.GetCurrentMeshHeadDistance(), vehicleTeamMember.GetCurrentMeshTailDistance()))
			{
			case EPositionRelationship.OverlapBehind:
			case EPositionRelationship.OverlapForward:
			case EPositionRelationship.Forward:
			{
				flag = true;
				float currentMeshCenterDistance = vehicleTeamMember.GetCurrentMeshCenterDistance();
				float num2 = BlackBoard.RootCenterToHead + vehicleTeamMember.GetMeshCenterToTail();
				float num3 = 300f + num2;
				if (currentMeshCenterDistance - beforeMoveRootDistance > num3)
				{
					int num4 = 100;
					float num5 = currentMeshCenterDistance - num3 + (float)num4;
					if (num5 < num)
					{
						num = num5;
					}
				}
				break;
			}
			}
		}
		if (flag)
		{
			MoveInfo.TryUpdateAdjustDistance(EMoveCheckResult.CrossSameRoadwayVehicle, num);
		}
	}

	private void CheckCrossNextRoadwayVehicle(float beforeMoveRootDistance, float afterMoveRootDistance)
	{
		UKuroRoadway nextRoadway = BlackBoard.NextRoadway;
		if (nextRoadway == null)
		{
			return;
		}
		VehicleStreamModel instance = VehicleStreamModel.Instance;
		HashSet<long> allVehicleInRoadway = instance.GetAllVehicleInRoadway(nextRoadway.Id);
		if (allVehicleInRoadway == null)
		{
			return;
		}
		bool flag = false;
		float num = afterMoveRootDistance;
		foreach (long item in allVehicleInRoadway)
		{
			if (item == BlackBoard.CreatureDataId)
			{
				continue;
			}
			VehicleTeamMember vehicleTeamMember = instance.GetVehicleTeamMember(item);
			if (vehicleTeamMember == null || Math.Abs(vehicleTeamMember.GetRelativeLocation().Y - BlackBoard.RelativeLocationToStart.Y) > (vehicleTeamMember.GetVehicleSize().Y + BlackBoard.VehicleSize.Y) * 0.5)
			{
				continue;
			}
			float currentSplineLength = BlackBoard.CurrentSplineLength;
			switch (CheckPositionalRelationshipToTarget(afterMoveRootDistance, currentSplineLength + vehicleTeamMember.GetCurrentMeshHeadDistance(), currentSplineLength + vehicleTeamMember.GetCurrentMeshTailDistance()))
			{
			case EPositionRelationship.OverlapBehind:
			case EPositionRelationship.OverlapForward:
			case EPositionRelationship.Forward:
			{
				flag = true;
				float currentMeshCenterDistance = vehicleTeamMember.GetCurrentMeshCenterDistance();
				float num2 = currentSplineLength - beforeMoveRootDistance;
				float num3 = BlackBoard.RootCenterToHead + vehicleTeamMember.GetMeshCenterToTail();
				float num4 = 600f + num3;
				if (currentMeshCenterDistance + num2 > num4)
				{
					float num5 = currentMeshCenterDistance - num4;
					if (num5 < 0f)
					{
						num5 += currentSplineLength;
					}
					if (num5 < num)
					{
						num = num5;
					}
				}
				break;
			}
			}
		}
		if (flag)
		{
			MoveInfo.TryUpdateAdjustDistance(EMoveCheckResult.CrossNextRoadwayVehicle, num);
		}
	}

	private void CheckVehicleHeadOverRoadOnWaitIntersection(float afterMoveRootDistance)
	{
		UKuroRoadway nextRoadway = BlackBoard.NextRoadway;
		if (nextRoadway != null && nextRoadway is UKuroRoadwayIntersection && VehicleStreamModel.Instance.CheckIntersectionRoadwayOccupied(nextRoadway.Id))
		{
			float rootCenterToHead = BlackBoard.RootCenterToHead;
			if (afterMoveRootDistance + rootCenterToHead >= BlackBoard.CurrentSplineLength && SubState != ERunningSubState.BrakingByIntersection)
			{
				float afterAdjustDistance = BlackBoard.CurrentSplineLength - rootCenterToHead;
				MoveInfo.TryUpdateAdjustDistance(EMoveCheckResult.HeadOverRoadOnWaitIntersection, afterAdjustDistance);
			}
		}
	}

	private void PredictedVariableSpeed()
	{
		if (SubState != ERunningSubState.BrakingByIntersection && SubState != ERunningSubState.BrakingByObstruction)
		{
			CheckSlowDownByTurn();
			CheckSlowDownByUpSlope();
			CheckSpeedUpByDownSlope();
		}
	}

	private void CheckSlowDownByTurn()
	{
	}

	private void CheckSlowDownByUpSlope()
	{
	}

	private void CheckSpeedUpByDownSlope()
	{
	}

	private void UpdateDesireLocationAndRotation()
	{
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		UKuroRoadway currentRoadway = BlackBoard.CurrentRoadway;
		if (currentRoadway == null)
		{
			return;
		}
		UKuroRoadway? lastRoadway = BlackBoard.LastRoadway;
		bool flag = ((lastRoadway != null) ? lastRoadway.RoadSpline : null) != null || BlackBoard.CurrentRootTailDistance >= 0f;
		if (VehicleStreamModel.Instance.EnableRotationOptimize & flag)
		{
			BlackBoard.GetHeadDistanceAndRoadway(BlackBoard.CurrentRootDistance, TmpDistanceAndRoadway);
			if (GetLocationWithRelativePosition(TmpDistanceAndRoadway.Roadway, TmpDistanceAndRoadway.Distance, CurrentHeadLocation))
			{
				BlackBoard.GetTailDistanceAndRoadway(BlackBoard.CurrentRootDistance, TmpDistanceAndRoadway);
				if (GetLocationWithRelativePosition(TmpDistanceAndRoadway.Roadway, TmpDistanceAndRoadway.Distance, CurrentTailLocation))
				{
					CurrentHeadLocation.Subtraction(CurrentTailLocation, CurrentDirection);
					CurrentDirection.Normalize(9.99999993922529E-09);
					CurrentDirection.Rotation((IRotator)(object)CurrentRotator);
					BlackBoard.DesireRotator.DeepCopy(CurrentRotator);
					CurrentDirection.Multiply((double)BlackBoard.RootCenterToTail, CurrentTail2Center);
					CurrentTailLocation.Addition(CurrentTail2Center, CurrentLocation);
					BlackBoard.DesireLocation.DeepCopy(CurrentLocation);
					BlackBoard.UpdateMoved = true;
				}
			}
		}
		else
		{
			USplineComponent roadSpline = currentRoadway.RoadSpline;
			Nullable val = ((roadSpline != null) ? new Nullable(roadSpline.D_GetTransformAtDistanceAlongSpline(BlackBoard.CurrentRootDistance, (ESplineCoordinateSpace)1, false)) : ((Nullable)null));
			if (val.HasValue)
			{
				FTransformDouble value = val.Value;
				FVectorDouble val2 = BlackBoard.RelativeLocationToStartWithoutX.ToUeVector(false);
				FVectorDouble val3 = value.TransformPositionNoScale(ref val2);
				BlackBoard.DesireLocation.DeepCopy(ref val3);
				Rotator desireRotator = BlackBoard.DesireRotator;
				value = val.Value;
				FQuat rotation = value.GetRotation();
				FRotator val4 = rotation.Rotator();
				desireRotator.DeepCopy(ref val4);
				BlackBoard.UpdateMoved = true;
			}
		}
	}

	private void SyncKeyPointToServer()
	{
		int num = -1;
		for (int i = 0; i < BlackBoard.KeyPointDistances.Count; i++)
		{
			float num2 = BlackBoard.KeyPointDistances[i];
			if (!BlackBoard.KeyPointDistanceSyncRecord.GetValueOrDefault(i, defaultValue: false) && BlackBoard.CurrentMeshHeadDistance >= num2)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			BlackBoard.KeyPointDistanceSyncRecord[num] = true;
			VehicleStreamController instance = VehicleStreamController.Instance;
			long creatureDataId = BlackBoard.CreatureDataId;
			UKuroRoadway? currentRoadway = BlackBoard.CurrentRoadway;
			instance.RequestNetworkEntityUpdateCurRoadPush(creatureDataId, (currentRoadway != null) ? currentRoadway.Id : 0, num);
		}
	}

	private bool GetLocationWithRelativePosition(UKuroRoadway? roadway, float distance, Vector outVector)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (roadway == null)
		{
			return false;
		}
		USplineComponent roadSpline = roadway.RoadSpline;
		Nullable val = ((roadSpline != null) ? new Nullable(roadSpline.D_GetTransformAtDistanceAlongSpline(distance, (ESplineCoordinateSpace)1, false)) : ((Nullable)null));
		if (!val.HasValue)
		{
			return false;
		}
		FTransformDouble value = val.Value;
		FVectorDouble val2 = BlackBoard.RelativeLocationToStartWithoutX.ToUeVector(false);
		FVectorDouble val3 = value.TransformPositionNoScale(ref val2);
		outVector.DeepCopy(ref val3);
		return true;
	}

	private float CalculateAcceleratedSpeedByBrakingDistance(float brakingDistance)
	{
		return (0f - BlackBoard.CurrentSpeed * BlackBoard.CurrentSpeed) / (2f * brakingDistance);
	}

	private void PlayBrakingAudio(float brakingDistance)
	{
		IsBrakingLoop = brakingDistance > 0.1f;
		string text = (IsBrakingLoop ? BlackBoard.BrakingAudio : BlackBoard.BrakingShortAudio);
		if (text != null && BrakingAudioHandle == 0)
		{
			BrakingAudioHandle = BlackBoard.OpenAudio(text, IsBrakingLoop);
		}
	}
}
