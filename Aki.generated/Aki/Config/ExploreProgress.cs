using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ExploreProgress : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? SpecialPlayerMapCache;

	private FrozenDictionary<int, int>? SubTypeScoreCache;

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

	public int Area
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ExploreType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SubTypeScoreLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PhantomSkillId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string UnlockTextId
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

	public string LockTextId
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

	public int UnlockCondition
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SpecialPlayerMapLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsRecommend
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsShowProgress
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsShowTrack
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string SpecialPlayerDesc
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

	public int UnlockTrackType
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LockTrackType
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AccessPathId
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TagType
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ExploreProgress GetRootAsExploreProgress(ByteBuffer _bb)
	{
		return GetRootAsExploreProgress(_bb, default);
	}

	public static ExploreProgress GetRootAsExploreProgress(ByteBuffer _bb, ExploreProgress obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ExploreProgress __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? SubTypeScore(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetUnlockTextIdBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetUnlockTextIdArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLockTextIdBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetLockTextIdArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public DicIntInt? SpecialPlayerMap(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetSpecialPlayerDescBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetSpecialPlayerDescArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Dictionary<int, int> SpecialPlayerMap()
	{
		return SpecialPlayerMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> SpecialPlayerMapIter()
	{
		int length = SpecialPlayerMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = SpecialPlayerMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> SubTypeScore()
	{
		return SubTypeScoreIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> SubTypeScoreIter()
	{
		int length = SubTypeScoreLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = SubTypeScore(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetSpecialPlayerMap(int key)
	{
		EnsureSpecialPlayerMapCacheIfNeeded();
		if (!SpecialPlayerMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetSubTypeScore(int key)
	{
		EnsureSubTypeScoreCacheIfNeeded();
		if (!SubTypeScoreCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureSpecialPlayerMapCacheIfNeeded()
	{
		if (SpecialPlayerMapCache == null)
		{
			SpecialPlayerMapCache = SpecialPlayerMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureSubTypeScoreCacheIfNeeded()
	{
		if (SubTypeScoreCache == null)
		{
			SubTypeScoreCache = SubTypeScoreIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetSpecialPlayerMapFrozenDict()
	{
		EnsureSpecialPlayerMapCacheIfNeeded();
		return SpecialPlayerMapCache;
	}

	public FrozenDictionary<int, int> GetSubTypeScoreFrozenDict()
	{
		EnsureSubTypeScoreCacheIfNeeded();
		return SubTypeScoreCache;
	}
}
