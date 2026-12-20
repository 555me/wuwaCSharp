using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MechaAudio : IFlatbufferObject
{
	private Table __p;

	private Dictionary<int, string>? LostEnergyEventMapCache;

	private Dictionary<int, string>? LostHealthEventMapCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string DodgeEvent
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int LostHealthEventMapLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string DeathEvent
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string EnterWaterEvent
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LeaveWaterEvent
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string HoverUpEvent
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string HoverDownEvent
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string StuntEvent
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string OpenTreasureBoxEvent
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ForbiddenAreaEvent
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string MechaOnlyAreaEvent
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SpeedLimitAreaEvent
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string EnterBattleEvent
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string KillTargetEvent
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RedNameAreaEvent
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int LostEnergyEventMapLength
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int StuntSkillIdsLength
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EnterFightDistance
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 1000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MechaAudio GetRootAsMechaAudio(ByteBuffer _bb)
	{
		return GetRootAsMechaAudio(_bb, default);
	}

	public static MechaAudio GetRootAsMechaAudio(ByteBuffer _bb, MechaAudio obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MechaAudio __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDodgeEventBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDodgeEventArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public DicIntString? LostHealthEventMap(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDeathEventBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetDeathEventArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEnterWaterEventBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetEnterWaterEventArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLeaveWaterEventBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetLeaveWaterEventArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetHoverUpEventBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetHoverUpEventArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetHoverDownEventBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetHoverDownEventArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetStuntEventBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetStuntEventArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetOpenTreasureBoxEventBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetOpenTreasureBoxEventArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetForbiddenAreaEventBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetForbiddenAreaEventArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMechaOnlyAreaEventBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetMechaOnlyAreaEventArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpeedLimitAreaEventBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetSpeedLimitAreaEventArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEnterBattleEventBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetEnterBattleEventArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetKillTargetEventBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetKillTargetEventArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRedNameAreaEventBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetRedNameAreaEventArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public DicIntString? LostEnergyEventMap(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int StuntSkillIds(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetStuntSkillIdsBytes()
	{
		return __p.__vector_as_span<int>(38, 4);
	}

	public int[] GetStuntSkillIdsArray()
	{
		return __p.__vector_as_array<int>(38) ?? Array.Empty<int>();
	}

	public Dictionary<int, string> LostEnergyEventMap()
	{
		return LostEnergyEventMapIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> LostEnergyEventMapIter()
	{
		int length = LostEnergyEventMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = LostEnergyEventMap(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public Dictionary<int, string> LostHealthEventMap()
	{
		return LostHealthEventMapIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> LostHealthEventMapIter()
	{
		int length = LostHealthEventMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = LostHealthEventMap(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public int[] StuntSkillIds()
	{
		return GetStuntSkillIdsArray();
	}

	public IEnumerable<int> StuntSkillIdsIter()
	{
		int length = StuntSkillIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return StuntSkillIds(i);
		}
	}

	public string? GetLostEnergyEventMap(int key)
	{
		EnsureLostEnergyEventMapCacheIfNeeded();
		if (!LostEnergyEventMapCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetLostHealthEventMap(int key)
	{
		EnsureLostHealthEventMapCacheIfNeeded();
		if (!LostHealthEventMapCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureLostEnergyEventMapCacheIfNeeded()
	{
		if (LostEnergyEventMapCache == null)
		{
			LostEnergyEventMapCache = LostEnergyEventMapIter().ToDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureLostHealthEventMapCacheIfNeeded()
	{
		if (LostHealthEventMapCache == null)
		{
			LostHealthEventMapCache = LostHealthEventMapIter().ToDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}
}
