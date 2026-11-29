using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.VehicleStream.StateMachineContainer;
using UnrealEngine;

namespace CSharpScript.Game.Module.VehicleStream;

[Model(0)]
public class VehicleStreamModel : ModelBase
{
	public readonly bool EnableDebug;

	public readonly bool EnableInteractionSinglePass;

	public readonly bool EnableRotationOptimize = true;

	public bool TransportSystemInitDone;

	public readonly Vector SplineLocation = Vector.Create();

	public readonly Rotator SplineRotation = Rotator.Create();

	public readonly Vector BasisForwardVector = Vector.Create();

	public readonly Vector BasisUpVector = Vector.Create();

	public readonly Vector BasisRightVector = Vector.Create();

	public readonly Vector CacheVector = Vector.Create();

	private readonly Dictionary<int, VehicleTeam> VehicleTeamMap = new Dictionary<int, VehicleTeam>();

	private readonly Dictionary<long, VehicleTeamMember> VehicleTeamMemberDict = new Dictionary<long, VehicleTeamMember>();

	private readonly Dictionary<int, int[]> Intersections = new Dictionary<int, int[]>();

	private readonly Dictionary<int, int> RoadwayId2IntersectionId = new Dictionary<int, int>();

	private readonly Dictionary<int, int[]> CrossingRoadway = new Dictionary<int, int[]>();

	private readonly Dictionary<int, HashSet<long>> VehiclesInRoadways = new Dictionary<int, HashSet<long>>();

	private readonly Dictionary<long, IRegisterVehicleData> WaitTransportInitVehicles = new Dictionary<long, IRegisterVehicleData>();

	private static VehicleStreamModel? _Instance;

	public static VehicleStreamModel Instance => _Instance;

	protected override bool OnLeaveLevel()
	{
		TransportSystemInitDone = false;
		Intersections.Clear();
		RoadwayId2IntersectionId.Clear();
		CrossingRoadway.Clear();
		VehiclesInRoadways.Clear();
		WaitTransportInitVehicles.Clear();
		return true;
	}

	public Dictionary<int, VehicleTeam> GetAllVehicleTeam()
	{
		return VehicleTeamMap;
	}

	public VehicleTeam? GetVehicleTeam(int teamId)
	{
		VehicleTeamMap.TryGetValue(teamId, out VehicleTeam value);
		return value;
	}

	public void AddVehicleTeam(int teamId, VehicleTeam team)
	{
		VehicleTeamMap[teamId] = team;
	}

	public bool RemoveTeamMember(long vehicleCreatureDataId)
	{
		VehicleTeamMember vehicleTeamMember = GetVehicleTeamMember(vehicleCreatureDataId);
		if (vehicleTeamMember == null)
		{
			return false;
		}
		GetVehicleTeam(vehicleTeamMember.TeamId)?.RemoveVehicleMember(vehicleCreatureDataId);
		vehicleTeamMember.Destroy();
		return true;
	}

	public VehicleTeamMember? GetVehicleTeamMember(long vehicleCreatureDataId)
	{
		VehicleTeamMemberDict.TryGetValue(vehicleCreatureDataId, out VehicleTeamMember value);
		return value;
	}

	public void OnAddVehicleTeamMember(long vehicleCreatureDataId, VehicleTeamMember member)
	{
		if (VehicleTeamMemberDict.TryGetValue(vehicleCreatureDataId, out VehicleTeamMember _))
		{
			Log.Instance.Error((ELogModule)309, (ELogAuthor)19, "[VehicleStream]VehicleStreamModel.OnAddVehicleTeamMember:同一个载具重复添加", new ReadOnlySpan<(string, object)>(("vehicleCreatureDataId", (object)vehicleCreatureDataId)));
		}
		else
		{
			VehicleTeamMemberDict[vehicleCreatureDataId] = member;
		}
	}

	public void OnRemoveVehicleTeamMember(long vehicleCreatureDataId)
	{
		VehicleTeamMemberDict.Remove(vehicleCreatureDataId);
	}

	public bool AddIntersection(int intersectionId, TArray<int> inRoadways)
	{
		if (Intersections.ContainsKey(intersectionId))
		{
			return false;
		}
		int[] array = new int[inRoadways.Num()];
		for (int i = 0; i < inRoadways.Num(); i++)
		{
			int num = inRoadways[i];
			RoadwayId2IntersectionId[num] = intersectionId;
			array[i] = num;
		}
		Intersections[intersectionId] = array;
		return true;
	}

	public bool RecordCrossingRoadways(int roadwayId, TArray<int> inCrossingRoadways)
	{
		if (CrossingRoadway.ContainsKey(roadwayId))
		{
			return false;
		}
		int[] array = new int[inCrossingRoadways.Num()];
		for (int i = 0; i < inCrossingRoadways.Num(); i++)
		{
			int num = inCrossingRoadways[i];
			array[i] = num;
		}
		CrossingRoadway[roadwayId] = array;
		return true;
	}

	public Vector? GetRelativePosition(int teamConfigId, int teamMemberIndex)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (teamConfigId <= 0)
		{
			return null;
		}
		Nullable config = ConfigVehicleTeamById.GetConfig(teamConfigId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)309, (ELogAuthor)19, "[VehicleStream]VehicleStreamModel.GetRelativePosition:找不到车队配置", new ReadOnlySpan<(string, object)>(("id", (object)teamConfigId)));
			return null;
		}
		Nullable val;
		if (!config.HasValue)
		{
			val = null;
		}
		else
		{
			VehicleTeam valueOrDefault = config.GetValueOrDefault();
			val = valueOrDefault.PositionList(teamMemberIndex);
		}
		return Vector.Create(val);
	}

	public void EnterRoadway(int roadwayId, long vehicleCreatureDataId)
	{
		if (!VehiclesInRoadways.TryGetValue(roadwayId, out HashSet<long> value))
		{
			value = new HashSet<long>();
			VehiclesInRoadways[roadwayId] = value;
		}
		value.Add(vehicleCreatureDataId);
	}

	public void ExitRoadway(int roadwayId, long vehicleCreatureDataId)
	{
		if (VehiclesInRoadways.TryGetValue(roadwayId, out HashSet<long> value) && value.Count != 0)
		{
			value.Remove(vehicleCreatureDataId);
		}
	}

	public HashSet<long>? GetAllVehicleInRoadway(int roadwayId)
	{
		VehiclesInRoadways.TryGetValue(roadwayId, out HashSet<long> value);
		return value;
	}

	public bool CheckIntersectionRoadwayOccupied(int inRoadwayId)
	{
		if (EnableInteractionSinglePass && VehiclesInRoadways.TryGetValue(inRoadwayId, out HashSet<long> value) && value.Count > 0)
		{
			return true;
		}
		int intersectionId = GetIntersectionId(inRoadwayId);
		if (!Intersections.TryGetValue(intersectionId, out int[] value2))
		{
			return false;
		}
		int[] array = value2;
		foreach (int num in array)
		{
			if (num != inRoadwayId && VehiclesInRoadways.TryGetValue(num, out HashSet<long> value3) && value3.Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	public void AddWaitTransportInitVehicle(long creatureDataId, IRegisterVehicleData data)
	{
		WaitTransportInitVehicles[creatureDataId] = data;
	}

	public Dictionary<long, IRegisterVehicleData> GetWaitTransportInitVehicles()
	{
		return WaitTransportInitVehicles;
	}

	public int GetIntersectionId(int roadwayId)
	{
		if (!RoadwayId2IntersectionId.TryGetValue(roadwayId, out var value))
		{
			return 0;
		}
		return value;
	}

	public static VehicleStreamModel GetOrCreateInstance()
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
		_Instance = new VehicleStreamModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static VehicleStreamModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
