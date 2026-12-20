using System;
using System.Collections.Generic;
using Aki.Protocol;

[Model(0)]
public class VehicleModel : ModelBase
{
	public Dictionary<int, ScenePlayerVehicleInfo> PlayerVehicleInfo = new Dictionary<int, ScenePlayerVehicleInfo>();

	public Dictionary<long, HashSet<int>> VehiclePlayerInfo = new Dictionary<long, HashSet<int>>();

	public Dictionary<long, EntityVehicleInfo> PassengerVehicleMap = new Dictionary<long, EntityVehicleInfo>();

	public Dictionary<long, Dictionary<long, EntityVehicleInfo>> VehiclePassengerMap = new Dictionary<long, Dictionary<long, EntityVehicleInfo>>();

	public bool IsReadyRiderSharing;

	public bool IsForbidRiderSharing;

	public Dictionary<int, VehicleRideSharingInfo> RideSharingInfoMap = new Dictionary<int, VehicleRideSharingInfo>();

	public HashSet<int> MaterialControllerHandles = new HashSet<int>();

	private int Uid;

	private Dictionary<int, KeepDrivingInfo>? KeepDrivingInfoList;

	private static VehicleModel? _Instance;

	public static VehicleModel Instance => _Instance;

	protected override bool OnChangeMode()
	{
		foreach (ScenePlayerVehicleInfo value in PlayerVehicleInfo.Values)
		{
			ScenePlayerVehicleInfo scenePlayerVehicleInfo = value.DeepCopy();
			scenePlayerVehicleInfo.VehicleCreatureId = 0L;
			scenePlayerVehicleInfo.ExitType = ELeaveVehicleType.StandUp;
			UpdatePlayerVehicleData(scenePlayerVehicleInfo);
			PassengerVehicleMap.Remove(scenePlayerVehicleInfo.EntityCreatureId);
		}
		PlayerVehicleInfo.Clear();
		VehiclePlayerInfo.Clear();
		RideSharingInfoMap.Clear();
		IsReadyRiderSharing = false;
		IsForbidRiderSharing = false;
		return true;
	}

	protected override bool OnClear()
	{
		MaterialControllerHandles.Clear();
		return true;
	}

	public void UpdateAllPlayerVehicleData(IReadOnlyList<ScenePlayerInformation> playerInfoList)
	{
		PlayerVehicleInfo.Clear();
		VehiclePlayerInfo.Clear();
		PostUpdateAllVehicleEntityData();
		Log.Instance.Info((ELogModule)246, (ELogAuthor)51, "[VehicleModel.UpdateAllPlayerVehicleData] 开始刷新全量载具数据", new ReadOnlySpan<(string, object)>(("PlayerNum", (object)playerInfoList.Count)));
		foreach (ScenePlayerInformation playerInfo in playerInfoList)
		{
			ScenePlayerVehicleInfo scenePlayerVehicleInfo = new ScenePlayerVehicleInfo();
			scenePlayerVehicleInfo.PlayerId = playerInfo.PlayerId;
			PlayerVehicleInfo[playerInfo.PlayerId] = scenePlayerVehicleInfo;
			if (playerInfo.VehicleInfoPb != null)
			{
				long? num = SceneTeamModel.Instance.GetTeamPlayerData(scenePlayerVehicleInfo.PlayerId)?.GetCurrentGroup()?.GetCurrentRole()?.CreatureDataId;
				if (!num.HasValue)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("PlayerId", playerInfo.PlayerId);
					buffer[1] = ("VehicleId", MathUtils.Instance.LongToNumber(playerInfo.VehicleInfoPb.EntityId));
					buffer[2] = ("Seat", playerInfo.VehicleInfoPb.SeatId);
					instance.Error((ELogModule)246, (ELogAuthor)51, "[VehicleModel.UpdateAllPlayerVehicleData] 刷新载具全量数据时无法获取对应PlayerId的CreatureId", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					scenePlayerVehicleInfo.EntityCreatureId = num.Value;
					scenePlayerVehicleInfo.VehicleCreatureId = MathUtils.Instance.LongToNumber(playerInfo.VehicleInfoPb.EntityId);
					scenePlayerVehicleInfo.Seat = playerInfo.VehicleInfoPb.SeatId;
					UpdatePlayerVehicleData(scenePlayerVehicleInfo);
				}
			}
		}
	}

	public void AddOtherPlayerVehicleData(int playerId)
	{
		ScenePlayerVehicleInfo scenePlayerVehicleInfo = new ScenePlayerVehicleInfo();
		scenePlayerVehicleInfo.PlayerId = playerId;
		PlayerVehicleInfo[playerId] = scenePlayerVehicleInfo;
		Log.Instance.Info((ELogModule)246, (ELogAuthor)51, "[VehicleModel.AddOtherPlayerVehicleData] 添加玩家载具信息", new ReadOnlySpan<(string, object)>(("PlayerId", (object)playerId)));
	}

	public void RemoveOtherPlayerVehicleData(int playerId)
	{
		ScenePlayerVehicleInfo value = null;
		PlayerVehicleInfo.TryGetValue(playerId, out value);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("PlayerId", value?.PlayerId);
		buffer[1] = ("PlayerCreatureId", value?.EntityCreatureId);
		buffer[2] = ("VehicleCreatureId", value?.VehicleCreatureId);
		buffer[3] = ("Seat", value?.Seat);
		instance.Info((ELogModule)246, (ELogAuthor)51, "[VehicleModel.RemoveOtherPlayerVehicleData] 移除玩家载具信息", (ReadOnlySpan<(string, object)>)buffer);
		if (value != null && value.VehicleCreatureId != 0L)
		{
			new ScenePlayerVehicleInfo
			{
				PlayerId = value.PlayerId,
				EntityCreatureId = value.EntityCreatureId,
				VehicleCreatureId = 0L,
				Seat = value.Seat
			};
			UpdatePlayerVehicleData(value);
		}
		PlayerVehicleInfo.Remove(playerId);
	}

	public void UpdatePlayerVehicleData(ScenePlayerVehicleInfo context)
	{
		ScenePlayerVehicleInfo scenePlayerVehicleInfo = PlayerVehicleInfo.GetValueOrDefault(context.PlayerId);
		if (scenePlayerVehicleInfo == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PlayerId", context.PlayerId);
			buffer[1] = ("Seat", context.Seat);
			instance.Info((ELogModule)246, (ELogAuthor)51, "[VehicleModel] 没有数据默认不在船上", (ReadOnlySpan<(string, object)>)buffer);
			scenePlayerVehicleInfo = new ScenePlayerVehicleInfo();
			scenePlayerVehicleInfo.PlayerId = context.PlayerId;
			scenePlayerVehicleInfo.EntityCreatureId = context.EntityCreatureId;
			scenePlayerVehicleInfo.VehicleCreatureId = 0L;
			scenePlayerVehicleInfo.Seat = context.Seat;
			PlayerVehicleInfo[context.PlayerId] = scenePlayerVehicleInfo;
		}
		bool flag = context.VehicleCreatureId != 0;
		if (!flag)
		{
			context.VehicleCreatureId = scenePlayerVehicleInfo.VehicleCreatureId;
			context.Seat = -1;
		}
		if (flag || scenePlayerVehicleInfo.VehicleCreatureId != 0L)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("PlayerId", context.PlayerId);
			buffer2[1] = ("PlayerCreatureId", context.EntityCreatureId);
			buffer2[2] = ("VehicleCreatureId", context.VehicleCreatureId);
			buffer2[3] = ("Seat", context.Seat);
			instance2.Info((ELogModule)246, (ELogAuthor)51, "[VehicleModel.UpdateVehicleData] 更新载具数据", (ReadOnlySpan<(string, object)>)buffer2);
			UpdateVehiclePlayerInfo(context);
			UpdatePlayerVehicleInfo(context);
			UpdateEntityVehicleData(context);
		}
	}

	private void UpdateVehiclePlayerInfo(ScenePlayerVehicleInfo context)
	{
		bool flag = context.Seat != -1;
		HashSet<int> hashSet = VehiclePlayerInfo.GetValueOrDefault(context.VehicleCreatureId);
		if (flag)
		{
			if (hashSet == null)
			{
				hashSet = new HashSet<int>();
				VehiclePlayerInfo[context.VehicleCreatureId] = hashSet;
			}
			hashSet.Add(context.PlayerId);
		}
		else if (hashSet == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PlayerId", context.PlayerId);
			buffer[1] = ("PlayerCreatureId", context.EntityCreatureId);
			buffer[2] = ("VehicleCreatureId", context.VehicleCreatureId);
			instance.Error((ELogModule)246, (ELogAuthor)51, "[VehicleModel.UpdateVehiclePlayerInfo] 更新载具数据失败，重复退出载具", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			hashSet.Remove(context.PlayerId);
			if (hashSet.Count == 0)
			{
				VehiclePlayerInfo.Remove(context.VehicleCreatureId);
			}
		}
	}

	private void UpdatePlayerVehicleInfo(ScenePlayerVehicleInfo context)
	{
		bool flag = context.Seat != -1;
		ScenePlayerVehicleInfo scenePlayerVehicleInfo = PlayerVehicleInfo[context.PlayerId];
		if (flag && scenePlayerVehicleInfo.VehicleCreatureId != 0L && (scenePlayerVehicleInfo.EntityCreatureId != context.EntityCreatureId || scenePlayerVehicleInfo.VehicleCreatureId != context.VehicleCreatureId))
		{
			ScenePlayerVehicleInfo scenePlayerVehicleInfo2 = scenePlayerVehicleInfo.DeepCopy();
			scenePlayerVehicleInfo2.Seat = -1;
			scenePlayerVehicleInfo2.ExitType = ELeaveVehicleType.StandUp;
			UpdateVehiclePlayerInfo(scenePlayerVehicleInfo2);
		}
		scenePlayerVehicleInfo.EntityCreatureId = context.EntityCreatureId;
		scenePlayerVehicleInfo.VehicleCreatureId = (flag ? context.VehicleCreatureId : 0);
		scenePlayerVehicleInfo.Seat = context.Seat;
		scenePlayerVehicleInfo.ExitType = context.ExitType;
	}

	public void UpdateEntityVehicleData(EntityVehicleInfo context)
	{
		long entityCreatureId = context.EntityCreatureId;
		EntityVehicleInfo valueOrDefault = PassengerVehicleMap.GetValueOrDefault(entityCreatureId);
		if (context.Seat == -1)
		{
			if (valueOrDefault == null)
			{
				return;
			}
			_ = valueOrDefault.VehicleCreatureId;
			if (false || valueOrDefault.VehicleCreatureId == 0L)
			{
				return;
			}
			context.VehicleCreatureId = valueOrDefault.VehicleCreatureId;
		}
		UpdateVehicleEntityInfo(context);
		UpdateEntityVehicleInfo(context);
	}

	public void UpdateEntityVehicleInfo(EntityVehicleInfo context)
	{
		bool flag = context.Seat != -1;
		EntityVehicleInfo entityVehicleInfo = PassengerVehicleMap.GetValueOrDefault(context.EntityCreatureId);
		if (entityVehicleInfo == null)
		{
			entityVehicleInfo = new EntityVehicleInfo();
			PassengerVehicleMap[context.EntityCreatureId] = entityVehicleInfo;
		}
		else if (flag && entityVehicleInfo.VehicleCreatureId != 0L && entityVehicleInfo.VehicleCreatureId != context.VehicleCreatureId)
		{
			EntityVehicleInfo entityVehicleInfo2 = entityVehicleInfo.DeepCopy();
			entityVehicleInfo2.Seat = -1;
			entityVehicleInfo2.ExitType = ELeaveVehicleType.StandUp;
			UpdateVehicleEntityInfo(entityVehicleInfo2);
		}
		entityVehicleInfo.EntityCreatureId = context.EntityCreatureId;
		entityVehicleInfo.VehicleCreatureId = (flag ? context.VehicleCreatureId : 0);
		entityVehicleInfo.Seat = context.Seat;
		entityVehicleInfo.ExitType = context.ExitType;
		PassengerVehicleMap[context.EntityCreatureId] = context;
	}

	public void UpdateVehicleEntityInfo(EntityVehicleInfo context)
	{
		bool flag = context.Seat != -1;
		Dictionary<long, EntityVehicleInfo> dictionary = VehiclePassengerMap.GetValueOrDefault(context.VehicleCreatureId);
		if (flag)
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<long, EntityVehicleInfo>();
				VehiclePassengerMap[context.VehicleCreatureId] = dictionary;
			}
			dictionary[context.EntityCreatureId] = context;
		}
		else if (dictionary == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityCreatureId", context.EntityCreatureId);
			buffer[1] = ("VehicleCreatureId", context.VehicleCreatureId);
			instance.Error((ELogModule)246, (ELogAuthor)51, "[VehicleModel.UpdateVehicleEntityInfo] 更新载具数据失败，重复退出载具", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			dictionary.Remove(context.EntityCreatureId);
			if (dictionary.Count == 0)
			{
				VehiclePlayerInfo.Remove(context.VehicleCreatureId);
			}
		}
	}

	public void PostUpdateAllVehicleEntityData()
	{
		foreach (EntityVehicleInfo value in PassengerVehicleMap.Values)
		{
			PostUpdateVehicleEntityData(value);
		}
	}

	public void PostUpdateVehicleEntityData(EntityVehicleInfo context)
	{
		if (context.Seat == -1)
		{
			Dictionary<long, EntityVehicleInfo> valueOrDefault = VehiclePassengerMap.GetValueOrDefault(context.VehicleCreatureId);
			valueOrDefault?.Remove(context.EntityCreatureId);
			if (valueOrDefault == null || valueOrDefault.Count == 0)
			{
				VehiclePassengerMap.Remove(context.VehicleCreatureId);
			}
			PassengerVehicleMap.Remove(context.EntityCreatureId);
		}
	}

	public List<ScenePlayerVehicleInfo> GetVehiclePlayerData(long vehicleCreatureId)
	{
		List<ScenePlayerVehicleInfo> list = new List<ScenePlayerVehicleInfo>();
		HashSet<int> valueOrDefault = VehiclePlayerInfo.GetValueOrDefault(vehicleCreatureId);
		if (valueOrDefault == null)
		{
			return list;
		}
		foreach (int item in valueOrDefault)
		{
			list.Add(PlayerVehicleInfo[item]);
		}
		return list;
	}

	public ScenePlayerVehicleInfo? GetPlayerVehicleData(int playerId)
	{
		return PlayerVehicleInfo.GetValueOrDefault(playerId);
	}

	public List<EntityVehicleInfo> GetVehicleEntityData(long creatureId)
	{
		List<EntityVehicleInfo> list = new List<EntityVehicleInfo>();
		Dictionary<long, EntityVehicleInfo> valueOrDefault = VehiclePassengerMap.GetValueOrDefault(creatureId);
		if (valueOrDefault == null)
		{
			return list;
		}
		foreach (KeyValuePair<long, EntityVehicleInfo> item in valueOrDefault)
		{
			list.Add(item.Value);
		}
		return list;
	}

	public EntityVehicleInfo? GetEntityVehicleData(long creatureId)
	{
		return PassengerVehicleMap.GetValueOrDefault(creatureId);
	}

	public void UpdateKeepDrivingInfo(float delta, VehicleMoveComponent moveComp)
	{
		if (KeepDrivingInfoList == null)
		{
			return;
		}
		foreach (KeyValuePair<int, KeepDrivingInfo> keepDrivingInfo in KeepDrivingInfoList)
		{
			if ((keepDrivingInfo.Value.CheckCondition == null || keepDrivingInfo.Value.CheckCondition()) && keepDrivingInfo.Value.UpdateDrivingInfo(delta, moveComp) && keepDrivingInfo.Value.RunAction != null)
			{
				keepDrivingInfo.Value.RunAction();
			}
		}
	}

	public int AddKeepDrivingInfo(KeepDrivingInfo info)
	{
		if (KeepDrivingInfoList == null)
		{
			KeepDrivingInfoList = new Dictionary<int, KeepDrivingInfo>();
		}
		Uid++;
		KeepDrivingInfoList[Uid] = info;
		return Uid;
	}

	public void RemoveKeepDrivingInfo(int index)
	{
		Dictionary<int, KeepDrivingInfo>? keepDrivingInfoList = KeepDrivingInfoList;
		if (keepDrivingInfoList != null && keepDrivingInfoList.ContainsKey(index))
		{
			KeepDrivingInfoList.Remove(index);
		}
	}

	public static VehicleModel GetOrCreateInstance()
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
		_Instance = new VehicleModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static VehicleModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
