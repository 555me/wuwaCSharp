using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Module.Transport;
using CSharpScript.Game.Module.VehicleStream.StateMachine;
using CSharpScript.Game.Module.VehicleStream.StateMachine.States;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.Module.VehicleStream.StateMachineContainer;

public class VehicleTeamMember : StateMachineContainer
{
	private readonly VehicleStateMachine StateMachine = new VehicleStateMachine();

	private readonly VehicleSmBlackBoard? BlackBoard;

	public override EStateContainerType Type => EStateContainerType.Vehicle;

	public override int Id => BlackBoard.PbDataId;

	public int TeamId => BlackBoard.TeamId;

	public VehicleTeamMember(int teamId, int memberId, long creatureDataId, int pbDataId, Vector startActorLocation, Rotator startActorRotator, Vector destinationLocation, int destRoadId, int destIndex, ITrafficNavigationConfig baseConfig, ITransportFindPathResult result)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		UKuroTransportNetworkSubsystem transportSystem = TransportNetworkController.Instance.GetTransportSystem();
		VehicleStreamModel instance = VehicleStreamModel.Instance;
		List<UKuroRoadway> list = new List<UKuroRoadway>();
		for (int i = 0; i < result.Roadways.Num(); i++)
		{
			UKuroRoadway val = result.Roadways.Get(i);
			list.Add(val);
			TArray<int> val2 = new TArray<int>();
			int intersectionId = transportSystem.GetIntersectionId(val.Id);
			transportSystem.GetRoadwaysAtSameIntersection(intersectionId, ref val2);
			instance.AddIntersection(intersectionId, val2);
			transportSystem.GetCrossingRoads(val.Id, ref val2);
			TArray<int> inCrossingRoadways = val2;
			instance.RecordCrossingRoadways(val.Id, inCrossingRoadways);
		}
		Vector val3 = Vector.Create();
		FVectorDouble roadStartPoint = result.RoadStartPoint;
		val3.DeepCopy(ref roadStartPoint);
		Vector val4 = Vector.Create();
		roadStartPoint = result.RoadEndPoint;
		val4.DeepCopy(ref roadStartPoint);
		RoadNetworkNavigationComponent component = ((Entity)CreatureModel.Instance.GetEntity(creatureDataId).Entity).GetComponent<RoadNetworkNavigationComponent>();
		BlackBoard = new VehicleSmBlackBoard(teamId, memberId, creatureDataId, pbDataId, startActorLocation, startActorRotator, destinationLocation, list, val3, val4, destRoadId, destIndex, component, baseConfig, SwitchState);
	}

	private void AddState<T>(EVehicleStateType stateType, Func<VehicleSmBlackBoard, T> ctor) where T : VehicleStateBase
	{
		T val = ctor(BlackBoard);
		val.Create();
		StateMachine.AddState(stateType, val);
	}

	public void Init()
	{
		AddState(EVehicleStateType.Born, (VehicleSmBlackBoard board) => new BornState(board));
		AddState(EVehicleStateType.Running, (VehicleSmBlackBoard board) => new RunningState(board));
		AddState(EVehicleStateType.Braking, (VehicleSmBlackBoard board) => new BrakingState(board));
		AddState(EVehicleStateType.Destroy, (VehicleSmBlackBoard board) => new DestroyState(board));
		StateMachine.Start(EVehicleStateType.Born);
	}

	public void Launch(USkeletalMeshComponent skeletalMeshComponent)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		BlackBoard.SkeletalMeshComponent = skeletalMeshComponent;
		BlackBoard.SkeletalMeshRelativeLocation.Reset();
		Vector skeletalMeshRelativeLocation = BlackBoard.SkeletalMeshRelativeLocation;
		FVector relativeLocation = ((USceneComponent)skeletalMeshComponent).RelativeLocation;
		FVectorDouble val = FVectorDouble.op_Implicit(ref relativeLocation);
		skeletalMeshRelativeLocation.DeepCopy(ref val);
		float num = (float)BlackBoard.ModelCenterOffsetX();
		BlackBoard.MeshCenterToHead = (float)BlackBoard.VehicleSize.X / 2f + num;
		BlackBoard.MeshCenterToTail = (float)BlackBoard.VehicleSize.X / 2f - num;
		BlackBoard.RootCenterToHead = BlackBoard.MeshCenterToHead + (float)BlackBoard.SkeletalMeshRelativeLocation.X;
		BlackBoard.RootCenterToTail = BlackBoard.MeshCenterToTail - (float)BlackBoard.SkeletalMeshRelativeLocation.X;
		BlackBoard.InitTrace();
		BlackBoard.IsLaunch = true;
	}

	public void Destroy()
	{
		StateMachine.Destroy();
		UKuroRoadway currentRoadway = BlackBoard.CurrentRoadway;
		if (currentRoadway != null)
		{
			VehicleStreamModel.Instance.ExitRoadway(currentRoadway.Id, BlackBoard.CreatureDataId);
		}
	}

	public void OnForceTick(float delta)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		BlackBoard.TickNum++;
		BlackBoard.TimeSinceLastTick += delta;
		BlackBoard.UpdateSkeletalMeshDistance();
		BlackBoard.UpdateRtpc(delta);
		if (VehicleStreamModel.Instance.EnableDebug)
		{
			RoadNetworkNavigationComponent roadNetworkNavigationComponent = BlackBoard.RoadNetworkNavigationComponent;
			FTransformDouble val = roadNetworkNavigationComponent.GetActorComponent().ActorTransform;
			FVectorDouble location = val.GetLocation();
			FVectorDouble val2 = location;
			location.Z += BlackBoard.VehicleSize.Z;
			if (BlackBoard.SkeletalMeshComponent != null)
			{
				val = ((USceneComponent)BlackBoard.SkeletalMeshComponent).D_K2_GetComponentToWorld();
				val2 = val.GetLocation();
				val2.Z += BlackBoard.VehicleSize.Z;
			}
			FLinearColor val3 = new FLinearColor(1f, 0f, 0f, 1f);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)GlobalData.World, val2, location, 2000f, val3, 0.05f, 10f);
			EVehicleStateType currentState = StateMachine.GetCurrentState();
			string value = roadNetworkNavigationComponent.GetModelBufferTime().ToString("F2");
			UKismetSystemLibrary.D_DrawDebugString((UObject)(object)GlobalData.World, val2, currentState.ToString() + $"_{value}_{BlackBoard?.WaitingModelBuffer}_{BlackBoard.RoadNetworkNavigationComponent.IsModelBufferCompTickEnabled()}", (AActor)null, (Nullable)val3, 0f);
		}
	}

	public void OnTick(ETickType tickType, float delta, int tickInterval)
	{
		if (BlackBoard.LastTickNum != BlackBoard.TickNum)
		{
			BlackBoard.TimeSinceLastTick = 0f;
			BlackBoard.UpdateMoved = false;
			CheckWaitModelBuffer();
			StateMachine.Update(delta);
			if (BlackBoard.UpdateMoved)
			{
				UpdateActorLocationAndRotation(tickType, delta, tickInterval);
			}
			BlackBoard.LastTickNum = BlackBoard.TickNum;
		}
	}

	public void OnEnterPlayerRange()
	{
		BlackBoard.IsInPlayerRange = true;
		StateMachine.OnEnterPlayerRange();
	}

	public void OnLeavePlayerRange()
	{
		BlackBoard.IsInPlayerRange = false;
		StateMachine.OnLeavePlayerRange();
		foreach (int item in BlackBoard.AudioHandleSet)
		{
			BlackBoard.StopAudio(item, bDelete: false);
		}
		BlackBoard.AudioHandleSet.Clear();
	}

	private bool CheckWaitModelBuffer()
	{
		RoadNetworkNavigationComponent roadNetworkNavigationComponent = BlackBoard.RoadNetworkNavigationComponent;
		if (BlackBoard.WaitingModelBuffer && roadNetworkNavigationComponent.HasModelBuffer())
		{
			return true;
		}
		BlackBoard.WaitingModelBuffer = false;
		bool flag = roadNetworkNavigationComponent.WasRecentlyRenderedOnScreen();
		if (flag && !BlackBoard.LastRenderOnScreen && roadNetworkNavigationComponent.HasModelBuffer())
		{
			BlackBoard.WaitingModelBuffer = true;
		}
		BlackBoard.LastRenderOnScreen = flag;
		return BlackBoard.WaitingModelBuffer;
	}

	private void UpdateActorLocationAndRotation(ETickType tickType, float delta, int tickInterval)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		BlackBoard.RoadNetworkNavigationComponent.SetLocationAndRotation(BlackBoard.DesireLocation.ToUeVector(false), BlackBoard.DesireRotator.ToUeRotator(), tickType, delta, tickInterval);
	}

	private bool SwitchState(EVehicleStateType state, string? reason = null)
	{
		return StateMachine.Switch(state, reason);
	}

	public float GetCurrentRootDistance()
	{
		return BlackBoard.CurrentRootDistance;
	}

	public float GetCurrentMeshCenterDistance()
	{
		return BlackBoard.CurrentMeshCenterDistance;
	}

	public float GetCurrentMeshHeadDistance()
	{
		return BlackBoard.CurrentMeshHeadDistance;
	}

	public float GetCurrentMeshTailDistance()
	{
		return BlackBoard.CurrentMeshTailDistance;
	}

	public Vector GetRelativeLocation()
	{
		return BlackBoard.RelativeLocationToStart;
	}

	public Vector GetDesireLocation()
	{
		return BlackBoard.DesireLocation;
	}

	public Rotator GetDesireRotator()
	{
		return BlackBoard.DesireRotator;
	}

	public Vector GetVehicleSize()
	{
		return BlackBoard.VehicleSize;
	}

	public float GetMeshCenterToTail()
	{
		return BlackBoard.MeshCenterToTail;
	}

	public float GetSpeed()
	{
		return BlackBoard.CurrentSpeed;
	}

	public Nullable GetBlockTarget()
	{
		return BlackBoard.BlockTarget;
	}

	public bool IsInBrakeState()
	{
		return StateMachine.GetCurrentState() == EVehicleStateType.Braking;
	}
}
