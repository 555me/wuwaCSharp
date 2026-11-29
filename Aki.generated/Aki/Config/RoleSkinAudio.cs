using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoleSkinAudio : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? LostHealthEventMapCache;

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

	public string Name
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

	public string FootstepEvent
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FoleyEvent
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

	public string FastClimbEvent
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

	public string VisionMorphEvent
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

	public string VisionSummonEvent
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

	public string OpenTreasureBoxEvent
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

	public string ScanTreasureBoxEvent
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

	public string JoinTeamEvent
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

	public int LostHealthEventMapLength
	{
		get
		{
			int num = __p.__offset(24);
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
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LowStrengthEvent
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

	public int BreakUpEventListLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string ExtremeDodgeEvent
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

	public string ParryEvent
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

	public string EnterBattleEvent
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string UnderAttackEvent
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string KnockUpEvent
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string EnterGlideEvent
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string UseExploreHookEvent
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ClimbLeapEvent
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AccelerateEvent
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string NatureEvent
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float NatureDelay
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return -1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RoleSkinAudio GetRootAsRoleSkinAudio(ByteBuffer _bb)
	{
		return GetRootAsRoleSkinAudio(_bb, default);
	}

	public static RoleSkinAudio GetRootAsRoleSkinAudio(ByteBuffer _bb, RoleSkinAudio obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoleSkinAudio __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFootstepEventBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetFootstepEventArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFoleyEventBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetFoleyEventArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFastClimbEventBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetFastClimbEventArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetVisionMorphEventBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetVisionMorphEventArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetVisionSummonEventBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetVisionSummonEventArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetOpenTreasureBoxEventBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetOpenTreasureBoxEventArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetScanTreasureBoxEventBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetScanTreasureBoxEventArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetJoinTeamEventBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetJoinTeamEventArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public DicIntString? LostHealthEventMap(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDeathEventBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetDeathEventArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLowStrengthEventBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetLowStrengthEventArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public string BreakUpEventList(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetExtremeDodgeEventBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetExtremeDodgeEventArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetParryEventBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetParryEventArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEnterBattleEventBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetEnterBattleEventArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUnderAttackEventBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetUnderAttackEventArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetKnockUpEventBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetKnockUpEventArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEnterGlideEventBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetEnterGlideEventArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUseExploreHookEventBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetUseExploreHookEventArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetClimbLeapEventBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetClimbLeapEventArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAccelerateEventBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetAccelerateEventArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNatureEventBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetNatureEventArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public string[] BreakUpEventList()
	{
		return BreakUpEventListIter().ToArray();
	}

	public IEnumerable<string> BreakUpEventListIter()
	{
		int length = BreakUpEventListLength;
		for (int i = 0; i < length; i++)
		{
			string text = BreakUpEventList(i);
			if (text != null)
			{
				yield return text;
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

	public string? GetLostHealthEventMap(int key)
	{
		EnsureLostHealthEventMapCacheIfNeeded();
		if (!LostHealthEventMapCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureLostHealthEventMapCacheIfNeeded()
	{
		if (LostHealthEventMapCache == null)
		{
			LostHealthEventMapCache = LostHealthEventMapIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetLostHealthEventMapFrozenDict()
	{
		EnsureLostHealthEventMapCacheIfNeeded();
		return LostHealthEventMapCache;
	}
}
