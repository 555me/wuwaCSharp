using System;
using System.Collections.Generic;

public class NpcVehicleInfo
{
	public int VehicleEntityId;

	public int SeatCount;

	public readonly List<NpcSeatInfo> NpcSeatInfoList = new List<NpcSeatInfo>();

	public NpcVehicleInfo(int entityId, int seatCount)
	{
		VehicleEntityId = entityId;
		SeatCount = seatCount;
	}

	public List<int> RemoveInvalidNpcInfos()
	{
		List<int> list = new List<int>();
		for (int num = NpcSeatInfoList.Count - 1; num >= 0; num--)
		{
			int npcEntityId = NpcSeatInfoList[num].NpcEntityId;
			Entity val = EntitySystem.Instance.Get(npcEntityId);
			if (val == null || !val.Active)
			{
				NpcSeatInfoList.RemoveAt(num);
				list.Add(npcEntityId);
			}
		}
		return list;
	}

	public bool HasAvailableSeat()
	{
		return NpcSeatInfoList.Count < SeatCount;
	}

	public int? ReserveNpc(int npcEntityId)
	{
		NpcSeatInfo npcSeatInfo = GetNpcSeatInfo(npcEntityId);
		if (npcSeatInfo != null)
		{
			return npcSeatInfo.Seat;
		}
		int validSeat = GetValidSeat();
		if (validSeat == -1)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)104, "[NpcVehicleInfo] 获取载具座位失败, 载具没有可用座位", new ReadOnlySpan<(string, object)>(("VehicleEntityId", (object)VehicleEntityId)));
			return null;
		}
		NpcSeatInfoList.Add(new NpcSeatInfo(npcEntityId, validSeat));
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("NpcEntityId", npcEntityId);
		buffer[1] = ("VehicleEntityId", VehicleEntityId);
		buffer[2] = ("Seat", validSeat);
		instance.Info((ELogModule)246, (ELogAuthor)104, "[NpcVehicleInfo] 注册NPC到载具成功", (ReadOnlySpan<(string, object)>)buffer);
		return validSeat;
	}

	public int? UnregisterNpc(int npcEntityId)
	{
		int num = NpcSeatInfoList.FindIndex((NpcSeatInfo npcInfo) => npcInfo.NpcEntityId == npcEntityId);
		if (num == -1)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("NpcEntityId", npcEntityId);
			buffer[1] = ("VehicleEntityId", VehicleEntityId);
			instance.Error((ELogModule)246, (ELogAuthor)104, "[NpcVehicleInfo] 从载具注销NPC失败, NPC不在队列中", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		int seat = NpcSeatInfoList[num].Seat;
		NpcSeatInfoList.RemoveAt(num);
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("NpcEntityId", npcEntityId);
		buffer2[1] = ("VehicleEntityId", VehicleEntityId);
		buffer2[2] = ("Seat", seat);
		instance2.Info((ELogModule)246, (ELogAuthor)104, "[NpcVehicleInfo] 从载具注销NPC成功", (ReadOnlySpan<(string, object)>)buffer2);
		return seat;
	}

	public bool SetNpcRideState(int npcEntityId, ENpcVehicleRideState state)
	{
		NpcSeatInfo npcSeatInfo = GetNpcSeatInfo(npcEntityId);
		if (npcSeatInfo == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("NpcEntityId", npcEntityId);
			buffer[1] = ("VehicleEntityId", VehicleEntityId);
			buffer[2] = ("State", state);
			instance.Error((ELogModule)246, (ELogAuthor)104, "[NpcVehicleInfo] 设置NPC载具状态失败, NPC不在队列中", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		npcSeatInfo.RideState = state;
		return true;
	}

	public ENpcVehicleRideState GetNpcRideState(int npcEntityId)
	{
		return GetNpcSeatInfo(npcEntityId)?.RideState ?? ENpcVehicleRideState.None;
	}

	public bool SetNpcTargetSplinePbDataId(int npcEntityId, int splinePbDataId)
	{
		NpcSeatInfo npcSeatInfo = GetNpcSeatInfo(npcEntityId);
		if (npcSeatInfo == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("NpcEntityId", npcEntityId);
			buffer[1] = ("VehicleEntityId", VehicleEntityId);
			buffer[2] = ("SplinePbDataId", splinePbDataId);
			instance.Error((ELogModule)246, (ELogAuthor)104, "[NpcVehicleInfo] 设置NPC目标样条PbDataId失败, NPC不在队列中", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		npcSeatInfo.TargetSplinePbDataId = splinePbDataId;
		return true;
	}

	public int? GetNpcTargetSplinePbDataId(int npcEntityId)
	{
		return GetNpcSeatInfo(npcEntityId)?.TargetSplinePbDataId;
	}

	public int? GetSeatByNpc(int npcEntityId)
	{
		return GetNpcSeatInfo(npcEntityId)?.Seat;
	}

	public int? GetNpcEntityIdBySplinePbDataId(int splinePbDataId)
	{
		if (splinePbDataId == 0)
		{
			return null;
		}
		return NpcSeatInfoList.Find((NpcSeatInfo npcInfo) => npcInfo.TargetSplinePbDataId == splinePbDataId)?.NpcEntityId;
	}

	public bool IsMovingToTarget()
	{
		return NpcSeatInfoList.Exists((NpcSeatInfo npcInfo) => npcInfo.RideState == ENpcVehicleRideState.MoveToTargetPoint);
	}

	public int? GetAvailableRouteNpcEntityId()
	{
		if (NpcSeatInfoList.Exists((NpcSeatInfo npcInfo) => npcInfo.RideState == ENpcVehicleRideState.WaitingToDismount))
		{
			return null;
		}
		return NpcSeatInfoList.Find((NpcSeatInfo npcInfo) => npcInfo.RideState == ENpcVehicleRideState.OnVehicleWaiting && npcInfo.TargetSplinePbDataId.HasValue && npcInfo.TargetSplinePbDataId > 0)?.NpcEntityId;
	}

	public void GetAllNpcEntityIds(List<int> outList)
	{
		outList.Clear();
		foreach (NpcSeatInfo npcSeatInfo in NpcSeatInfoList)
		{
			outList.Add(npcSeatInfo.NpcEntityId);
		}
	}

	private NpcSeatInfo? GetNpcSeatInfo(int npcEntityId)
	{
		return NpcSeatInfoList.Find((NpcSeatInfo npcInfo) => npcInfo.NpcEntityId == npcEntityId);
	}

	private int GetValidSeat()
	{
		if (!HasAvailableSeat())
		{
			return -1;
		}
		int seat;
		for (seat = 0; seat < SeatCount; seat++)
		{
			if (!NpcSeatInfoList.Exists((NpcSeatInfo npcInfo) => npcInfo.Seat == seat))
			{
				return seat;
			}
		}
		return -1;
	}
}
