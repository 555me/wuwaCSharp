using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct CharacterAudioConfig : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? HpLostCache;

	private FrozenDictionary<int, string>? RankupCache;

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

	public int HpLostLength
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

	public string Chest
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

	public string Effort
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

	public string EffortLow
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

	public float EffortCd
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int RankupLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string JoinTeam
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

	public string FirstGet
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

	public string MutantTransform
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

	public string MutantSummon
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static CharacterAudioConfig GetRootAsCharacterAudioConfig(ByteBuffer _bb)
	{
		return GetRootAsCharacterAudioConfig(_bb, default);
	}

	public static CharacterAudioConfig GetRootAsCharacterAudioConfig(ByteBuffer _bb, CharacterAudioConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public CharacterAudioConfig __assign(int _i, ByteBuffer _bb)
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

	public DicIntString? HpLost(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetChestBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetChestArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEffortBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetEffortArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEffortLowBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetEffortLowArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public DicIntString? Rankup(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetJoinTeamBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetJoinTeamArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFirstGetBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetFirstGetArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMutantTransformBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetMutantTransformArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMutantSummonBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetMutantSummonArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Dictionary<int, string> HpLost()
	{
		return HpLostIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> HpLostIter()
	{
		int length = HpLostLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = HpLost(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public Dictionary<int, string> Rankup()
	{
		return RankupIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> RankupIter()
	{
		int length = RankupLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = Rankup(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public string? GetHpLost(int key)
	{
		EnsureHpLostCacheIfNeeded();
		if (!HpLostCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetRankup(int key)
	{
		EnsureRankupCacheIfNeeded();
		if (!RankupCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureHpLostCacheIfNeeded()
	{
		if (HpLostCache == null)
		{
			HpLostCache = HpLostIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureRankupCacheIfNeeded()
	{
		if (RankupCache == null)
		{
			RankupCache = RankupIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetHpLostFrozenDict()
	{
		EnsureHpLostCacheIfNeeded();
		return HpLostCache;
	}

	public FrozenDictionary<int, string> GetRankupFrozenDict()
	{
		EnsureRankupCacheIfNeeded();
		return RankupCache;
	}
}
