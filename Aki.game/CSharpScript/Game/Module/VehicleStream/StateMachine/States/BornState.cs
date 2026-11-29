using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Module.VehicleStream.StateMachineContainer;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.Module.VehicleStream.StateMachine.States;

public class BornState : VehicleStateBase
{
	public BornState(VehicleSmBlackBoard blackBoard)
		: base(EVehicleStateType.Born, blackBoard)
	{
	}

	protected override void OnEnter(EVehicleStateType lastState, string? reason = null)
	{
		EnterNextRoadway();
		CalculateStartPointInfo();
		CalculateEndPointInfo();
		List<long> list = CheckSameRoadwayVehicleOverlap(BlackBoard.CurrentRootDistance);
		if (list != null && list.Count > 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("selfCreatureDataId", BlackBoard.CreatureDataId);
			buffer[1] = ("重叠载具", list);
			instance.Error((ELogModule)309, (ELogAuthor)19, "载具出生时与其他载具重叠", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	protected override void OnUpdate(float delta)
	{
		EVehicleStateType eVehicleStateType = CheckGetNextState();
		if (eVehicleStateType != EVehicleStateType.None)
		{
			List<long> list = CheckSameRoadwayVehicleOverlap(BlackBoard.CurrentRootDistance);
			if (list != null && list.Count > 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("selfCreatureDataId", BlackBoard.CreatureDataId);
				buffer[1] = ("重叠载具", list);
				instance.Error((ELogModule)309, (ELogAuthor)19, "载具启动时与其他载具重叠", (ReadOnlySpan<(string, object)>)buffer);
			}
			BlackBoard.SwitchState(eVehicleStateType);
		}
	}

	protected override void OnExit(EVehicleStateType nextState)
	{
		InitAudio();
	}

	protected override EVehicleStateType CheckGetNextState()
	{
		if (!BlackBoard.IsLaunch)
		{
			return EVehicleStateType.None;
		}
		return EVehicleStateType.Running;
	}

	private List<long>? CheckSameRoadwayVehicleOverlap(float currentFrameRootDistance)
	{
		UKuroRoadway currentRoadway = BlackBoard.CurrentRoadway;
		if (currentRoadway == null)
		{
			return null;
		}
		VehicleStreamModel instance = VehicleStreamModel.Instance;
		HashSet<long> allVehicleInRoadway = instance.GetAllVehicleInRoadway(currentRoadway.Id);
		if (allVehicleInRoadway == null)
		{
			return null;
		}
		List<long> list = new List<long>();
		foreach (long item in allVehicleInRoadway)
		{
			if (item == BlackBoard.CreatureDataId)
			{
				continue;
			}
			VehicleTeamMember vehicleTeamMember = instance.GetVehicleTeamMember(item);
			if (vehicleTeamMember != null && !(Math.Abs(vehicleTeamMember.GetRelativeLocation().Y - BlackBoard.RelativeLocationToStart.Y) > (vehicleTeamMember.GetVehicleSize().Y + BlackBoard.VehicleSize.Y) * 0.5))
			{
				EPositionRelationship ePositionRelationship = CheckPositionalRelationshipToTarget(currentFrameRootDistance, vehicleTeamMember.GetCurrentMeshHeadDistance(), vehicleTeamMember.GetCurrentMeshTailDistance());
				if (ePositionRelationship == EPositionRelationship.OverlapBehind || ePositionRelationship == EPositionRelationship.OverlapForward)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private void CalculateStartPointInfo()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		UKuroRoadway startRoadway = BlackBoard.StartRoadway;
		if (((startRoadway != null) ? startRoadway.RoadSpline : null) != null)
		{
			USplineComponent roadSpline = startRoadway.RoadSpline;
			FVectorDouble val = BlackBoard.StartActorLocation.ToUeVector(false);
			float num = roadSpline.D_FindInputKeyClosestToWorldLocation(ref val);
			FTransformDouble val2 = startRoadway.RoadSpline.D_GetTransformAtSplineInputKey(num, (ESplineCoordinateSpace)0, false);
			val = BlackBoard.StartActorLocation.ToUeVector(false);
			FVectorDouble val3 = val2.InverseTransformPosition(ref val);
			BlackBoard.RelativeLocationToStart.DeepCopy(ref val3);
			CheckAndSetZero(BlackBoard.RelativeLocationToStart);
			BlackBoard.RelativeLocationToStartWithoutX.DeepCopy(BlackBoard.RelativeLocationToStart);
			BlackBoard.RelativeLocationToStartWithoutX.X = 0.0;
			BlackBoard.CurrentSplineLength = startRoadway.RoadSpline.GetSplineLength();
			BlackBoard.CurrentRootDistance = startRoadway.RoadSpline.GetDistanceAlongSplineAtSplineInputKey(num);
		}
	}

	private void CalculateEndPointInfo()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		UKuroRoadway endRoadway = BlackBoard.EndRoadway;
		if (((endRoadway != null) ? endRoadway.RoadSpline : null) != null)
		{
			USplineComponent roadSpline = endRoadway.RoadSpline;
			FVectorDouble val = BlackBoard.EndLocationInRoad.ToUeVector(false);
			float num = roadSpline.D_FindInputKeyClosestToWorldLocation(ref val);
			BlackBoard.EndPointInSplineDistance = endRoadway.RoadSpline.GetDistanceAlongSplineAtSplineInputKey(num);
		}
	}

	private void InitAudio()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		Entity entity = ((EntityComponent)BlackBoard.RoadNetworkNavigationComponent).Entity;
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			return;
		}
		CustomAudioControlComponent component = entity.GetComponent<CustomAudioControlComponent>();
		if (component == null)
		{
			return;
		}
		IAudioControlType audioControlConfig = component.GetAudioControlConfig();
		if (audioControlConfig != null)
		{
			ITrafficAudioControl val = (ITrafficAudioControl)(object)((audioControlConfig is ITrafficAudioControl) ? audioControlConfig : null);
			if (val != null && (int)audioControlConfig.Type == 1)
			{
				BlackBoard.HornAudio = AudioSystem.Instance.parseAudioEventPath(val.HornAudio);
				BlackBoard.BrakingAudio = AudioSystem.Instance.parseAudioEventPath(val.BrakingAudio);
				BlackBoard.BrakingShortAudio = AudioSystem.Instance.parseAudioEventPath(val.BrakingShortAudio);
				BlackBoard.EngineAudio = AudioSystem.Instance.parseAudioEventPath(val.EngineAudio);
			}
		}
	}

	private void CheckAndSetZero(Vector relativeLocation)
	{
		if (Math.Abs(relativeLocation.X) < 9.999999747378752E-05)
		{
			relativeLocation.X = 0.0;
		}
		if (Math.Abs(relativeLocation.Y) < 9.999999747378752E-05)
		{
			relativeLocation.Y = 0.0;
		}
		if (Math.Abs(relativeLocation.Z) < 9.999999747378752E-05)
		{
			relativeLocation.Z = 0.0;
		}
	}
}
