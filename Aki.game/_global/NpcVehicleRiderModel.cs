using System;
using System.Collections.Generic;

[Model(0)]
public class NpcVehicleRiderModel : ModelBase
{
	private readonly HashSet<int> FreeVehicleSet = new HashSet<int>();

	private readonly Dictionary<int, NpcVehicleInfo> VehicleToNpcInfoMap = new Dictionary<int, NpcVehicleInfo>();

	private readonly List<int> TmpNpcEntityIdList = new List<int>();

	private static NpcVehicleRiderModel? _Instance;

	public static NpcVehicleRiderModel Instance => _Instance;

	protected override bool OnClear()
	{
		FreeVehicleSet.Clear();
		VehicleToNpcInfoMap.Clear();
		TmpNpcEntityIdList.Clear();
		return true;
	}

	public void AddFreeVehicle(int vehicleEntityId, int seatCount)
	{
		RegisterVehicle(vehicleEntityId, seatCount);
	}

	public void RegisterVehicle(int vehicleEntityId, int seatCount)
	{
		if (vehicleEntityId != 0)
		{
			CreateVehicleInfo(vehicleEntityId, seatCount).SeatCount = seatCount;
			RefreshVehicleFreeState(vehicleEntityId);
		}
	}

	public void RemoveFreeVehicle(int vehicleEntityId)
	{
		RemoveVehicle(vehicleEntityId);
	}

	private NpcVehicleInfo CreateVehicleInfo(int vehicleEntityId, int seatCount)
	{
		NpcVehicleInfo npcVehicleInfo = VehicleToNpcInfoMap.GetValueOrDefault(vehicleEntityId);
		if (npcVehicleInfo == null)
		{
			npcVehicleInfo = new NpcVehicleInfo(vehicleEntityId, seatCount);
			VehicleToNpcInfoMap[vehicleEntityId] = npcVehicleInfo;
		}
		else
		{
			npcVehicleInfo.SeatCount = seatCount;
		}
		return npcVehicleInfo;
	}

	private void AddFreeVehicleInternal(int vehicleEntityId)
	{
		if (!FreeVehicleSet.Contains(vehicleEntityId))
		{
			FreeVehicleSet.Add(vehicleEntityId);
		}
	}

	public int? TryReserveVehicleSeat(int npcEntityId, int vehicleEntityId)
	{
		if (npcEntityId == 0 || vehicleEntityId == 0)
		{
			return null;
		}
		int? ridingVehicle = GetRidingVehicle(npcEntityId);
		if (ridingVehicle.HasValue && ridingVehicle != vehicleEntityId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("NpcEntityId", npcEntityId);
			buffer[1] = ("OldVehicleEntityId", ridingVehicle);
			buffer[2] = ("NewVehicleEntityId", vehicleEntityId);
			instance.Error((ELogModule)243, (ELogAuthor)104, "[NpcVehicleRiderModel] NPC在已经预占或乘坐一个载具的情况下, 尝试预占另一个载具", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		NpcVehicleInfo valueOrDefault = VehicleToNpcInfoMap.GetValueOrDefault(vehicleEntityId);
		if (valueOrDefault == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("NpcEntityId", npcEntityId);
			buffer2[1] = ("VehicleEntityId", vehicleEntityId);
			instance2.Error((ELogModule)243, (ELogAuthor)104, "[NpcVehicleRiderModel] 预占载具失败, 载具未注册", (ReadOnlySpan<(string, object)>)buffer2);
			return null;
		}
		int? num = valueOrDefault.ReserveNpc(npcEntityId);
		if (!num.HasValue)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("NpcEntityId", npcEntityId);
			buffer3[1] = ("VehicleEntityId", vehicleEntityId);
			instance3.Error((ELogModule)243, (ELogAuthor)104, "[NpcVehicleRiderModel] 预占载具失败, 载具没有可用座位但仍Free状态, 可能数据异常", (ReadOnlySpan<(string, object)>)buffer3);
			RefreshVehicleFreeState(vehicleEntityId);
			return null;
		}
		RefreshVehicleFreeState(vehicleEntityId);
		Log instance4 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
		buffer4[0] = ("NpcEntityId", npcEntityId);
		buffer4[1] = ("VehicleEntityId", vehicleEntityId);
		buffer4[2] = ("Seat", num);
		instance4.Info((ELogModule)243, (ELogAuthor)104, "[NpcVehicleRiderModel] 预占NPC与载具座位成功", (ReadOnlySpan<(string, object)>)buffer4);
		return num;
	}

	public bool ReserveVehicle(int npcEntityId, int vehicleEntityId)
	{
		return TryReserveVehicleSeat(npcEntityId, vehicleEntityId).HasValue;
	}

	public int? ReleaseVehicle(int npcEntityId, int vehicleEntityId = 0)
	{
		NpcVehicleInfo npcVehicleInfo = ((vehicleEntityId != 0) ? VehicleToNpcInfoMap.GetValueOrDefault(vehicleEntityId) : FindVehicleInfoByNpc(npcEntityId));
		if (npcVehicleInfo == null)
		{
			Log.Instance.Error((ELogModule)243, (ELogAuthor)104, "[NpcVehicleRiderModel] 释放载具失败, NPC没有预占或乘坐任何载具", new ReadOnlySpan<(string, object)>(("NpcEntityId", (object)npcEntityId)));
			return null;
		}
		int? num = npcVehicleInfo.UnregisterNpc(npcEntityId);
		if (!num.HasValue)
		{
			return null;
		}
		RefreshVehicleFreeState(npcVehicleInfo.VehicleEntityId);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("NpcEntityId", npcEntityId);
		buffer[1] = ("VehicleEntityId", npcVehicleInfo.VehicleEntityId);
		buffer[2] = ("Seat", num);
		instance.Info((ELogModule)243, (ELogAuthor)104, "[NpcVehicleRiderModel] 解绑NPC与载具成功", (ReadOnlySpan<(string, object)>)buffer);
		return num;
	}

	public List<int> RemoveVehicle(int vehicleEntityId)
	{
		List<int> list = new List<int>();
		NpcVehicleInfo valueOrDefault = VehicleToNpcInfoMap.GetValueOrDefault(vehicleEntityId);
		if (valueOrDefault != null)
		{
			valueOrDefault.GetAllNpcEntityIds(TmpNpcEntityIdList);
			foreach (int tmpNpcEntityId in TmpNpcEntityIdList)
			{
				list.Add(tmpNpcEntityId);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("NpcEntityId", tmpNpcEntityId);
				buffer[1] = ("VehicleEntityId", vehicleEntityId);
				instance.Info((ELogModule)243, (ELogAuthor)104, "[NpcVehicleRiderModel] 移除载具，自动解绑NPC", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		VehicleToNpcInfoMap.Remove(vehicleEntityId);
		RemoveFreeVehicleInternal(vehicleEntityId);
		return list;
	}

	public int? GetRidingVehicle(int npcEntityId)
	{
		return FindVehicleInfoByNpc(npcEntityId)?.VehicleEntityId;
	}

	public int? GetRideSeat(int npcEntityId, int vehicleEntityId = 0)
	{
		if (vehicleEntityId != 0)
		{
			return VehicleToNpcInfoMap.GetValueOrDefault(vehicleEntityId)?.GetSeatByNpc(npcEntityId);
		}
		return FindVehicleInfoByNpc(npcEntityId)?.GetSeatByNpc(npcEntityId);
	}

	public bool SetNpcVehicleRideState(int npcEntityId, ENpcVehicleRideState state)
	{
		if (state == ENpcVehicleRideState.None)
		{
			return ReleaseVehicle(npcEntityId).HasValue;
		}
		NpcVehicleInfo npcVehicleInfo = FindVehicleInfoByNpc(npcEntityId);
		if (npcVehicleInfo == null || !npcVehicleInfo.SetNpcRideState(npcEntityId, state))
		{
			return false;
		}
		RefreshVehicleFreeState(npcVehicleInfo.VehicleEntityId);
		return true;
	}

	public ENpcVehicleRideState GetNpcVehicleRideState(int npcEntityId)
	{
		return FindVehicleInfoByNpc(npcEntityId)?.GetNpcRideState(npcEntityId) ?? ENpcVehicleRideState.None;
	}

	public bool SetNpcTargetSplinePbDataId(int npcEntityId, int splinePbDataId)
	{
		return FindVehicleInfoByNpc(npcEntityId)?.SetNpcTargetSplinePbDataId(npcEntityId, splinePbDataId) ?? false;
	}

	public int? GetNpcTargetSplinePbDataId(int npcEntityId)
	{
		return FindVehicleInfoByNpc(npcEntityId)?.GetNpcTargetSplinePbDataId(npcEntityId);
	}

	public bool GetVehicleIsWaitingNpc(int vehicleEntityId, int checkState)
	{
		NpcVehicleInfo valueOrDefault = VehicleToNpcInfoMap.GetValueOrDefault(vehicleEntityId);
		if (valueOrDefault == null)
		{
			return false;
		}
		foreach (NpcSeatInfo npcSeatInfo in valueOrDefault.NpcSeatInfoList)
		{
			if (npcSeatInfo.RideState == ENpcVehicleRideState.MoveToVehicle && checkState == 0)
			{
				return true;
			}
			if (npcSeatInfo.RideState == ENpcVehicleRideState.WaitingToDismount && checkState == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsVehicleMovingToTarget(int vehicleEntityId)
	{
		return VehicleToNpcInfoMap.GetValueOrDefault(vehicleEntityId)?.IsMovingToTarget() ?? false;
	}

	public int? GetAvailableRouteNpc(int vehicleEntityId)
	{
		return VehicleToNpcInfoMap.GetValueOrDefault(vehicleEntityId)?.GetAvailableRouteNpcEntityId();
	}

	public int? ActivateNpcRouteBySpline(int vehicleEntityId, int splinePbDataId)
	{
		NpcVehicleInfo valueOrDefault = VehicleToNpcInfoMap.GetValueOrDefault(vehicleEntityId);
		if (valueOrDefault == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("VehicleEntityId", vehicleEntityId);
			buffer[1] = ("SplinePbDataId", splinePbDataId);
			instance.Error((ELogModule)243, (ELogAuthor)104, "[NpcVehicleRiderModel] 激活样条路线失败, 载具未注册", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		int? npcEntityIdBySplinePbDataId = valueOrDefault.GetNpcEntityIdBySplinePbDataId(splinePbDataId);
		if (!npcEntityIdBySplinePbDataId.HasValue)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("VehicleEntityId", vehicleEntityId);
			buffer2[1] = ("SplinePbDataId", splinePbDataId);
			instance2.Error((ELogModule)243, (ELogAuthor)104, "[NpcVehicleRiderModel] 激活样条路线失败, 该样条在载具上无对应乘客", (ReadOnlySpan<(string, object)>)buffer2);
			return null;
		}
		if (!valueOrDefault.SetNpcRideState(npcEntityIdBySplinePbDataId.Value, ENpcVehicleRideState.MoveToTargetPoint))
		{
			return null;
		}
		RefreshVehicleFreeState(vehicleEntityId);
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
		buffer3[0] = ("NpcEntityId", npcEntityIdBySplinePbDataId);
		buffer3[1] = ("VehicleEntityId", vehicleEntityId);
		buffer3[2] = ("SplinePbDataId", splinePbDataId);
		instance3.Info((ELogModule)243, (ELogAuthor)104, "[NpcVehicleRiderModel] 激活样条路线, NPC进入前往目标点状态", (ReadOnlySpan<(string, object)>)buffer3);
		return npcEntityIdBySplinePbDataId;
	}

	public void RefreshVehicleRuntimeInfo(int vehicleEntityId)
	{
		NpcVehicleInfo valueOrDefault = VehicleToNpcInfoMap.GetValueOrDefault(vehicleEntityId);
		if (valueOrDefault == null)
		{
			RemoveFreeVehicleInternal(vehicleEntityId);
			return;
		}
		foreach (int item in valueOrDefault.RemoveInvalidNpcInfos())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("NpcEntityId", item);
			buffer[1] = ("VehicleEntityId", vehicleEntityId);
			instance.Info((ELogModule)243, (ELogAuthor)104, "[NpcVehicleRiderModel] 刷新载具时移除失效NPC占位", (ReadOnlySpan<(string, object)>)buffer);
		}
		RefreshVehicleFreeState(vehicleEntityId);
	}

	public void RefreshAllVehicleRuntimeInfo()
	{
		foreach (int key in VehicleToNpcInfoMap.Keys)
		{
			RefreshVehicleRuntimeInfo(key);
		}
	}

	private void RefreshVehicleFreeState(int vehicleEntityId)
	{
		NpcVehicleInfo valueOrDefault = VehicleToNpcInfoMap.GetValueOrDefault(vehicleEntityId);
		if (valueOrDefault == null || !valueOrDefault.HasAvailableSeat())
		{
			RemoveFreeVehicleInternal(vehicleEntityId);
		}
		else
		{
			AddFreeVehicleInternal(vehicleEntityId);
		}
	}

	private void RemoveFreeVehicleInternal(int vehicleEntityId)
	{
		FreeVehicleSet.Remove(vehicleEntityId);
	}

	public void GetCurrentFreeVehicleList(List<int> outList)
	{
		outList.Clear();
		foreach (int item in FreeVehicleSet)
		{
			outList.Add(item);
		}
	}

	public bool CheckVehicleIsFree(int vehicleEntityId)
	{
		return VehicleToNpcInfoMap.GetValueOrDefault(vehicleEntityId)?.HasAvailableSeat() ?? true;
	}

	private NpcVehicleInfo? FindVehicleInfoByNpc(int npcEntityId)
	{
		foreach (NpcVehicleInfo value in VehicleToNpcInfoMap.Values)
		{
			if (value.GetSeatByNpc(npcEntityId).HasValue)
			{
				return value;
			}
		}
		return null;
	}

	public static NpcVehicleRiderModel GetOrCreateInstance()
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
		_Instance = new NpcVehicleRiderModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static NpcVehicleRiderModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
