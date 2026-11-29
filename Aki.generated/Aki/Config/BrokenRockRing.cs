using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct BrokenRockRing : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? BonusRateCache;

	private FrozenDictionary<int, int>? SpeedCache;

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

	public int InvalidBoxLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RandomBoxLength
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

	public int PerfectBox
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BonusRateLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int GoodScore
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 10;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PerfectScore
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 30;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BonusScore
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 10;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SpeedLength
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

	public int ColdTime
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 500;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MultiBoxGroup
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int OffsetLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsAnticlockwise
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static BrokenRockRing GetRootAsBrokenRockRing(ByteBuffer _bb)
	{
		return GetRootAsBrokenRockRing(_bb, default);
	}

	public static BrokenRockRing GetRootAsBrokenRockRing(ByteBuffer _bb, BrokenRockRing obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public BrokenRockRing __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IntArray? InvalidBox(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int RandomBox(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRandomBoxBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetRandomBoxArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public DicIntInt? BonusRate(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? Speed(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int Offset(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetOffsetBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetOffsetArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public Dictionary<int, int> BonusRate()
	{
		return BonusRateIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> BonusRateIter()
	{
		int length = BonusRateLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = BonusRate(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public IntArray[] InvalidBox()
	{
		return InvalidBoxIter().ToArray();
	}

	public IEnumerable<IntArray> InvalidBoxIter()
	{
		int length = InvalidBoxLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = InvalidBox(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}

	public int[] Offset()
	{
		return GetOffsetArray();
	}

	public IEnumerable<int> OffsetIter()
	{
		int length = OffsetLength;
		for (int i = 0; i < length; i++)
		{
			yield return Offset(i);
		}
	}

	public int[] RandomBox()
	{
		return GetRandomBoxArray();
	}

	public IEnumerable<int> RandomBoxIter()
	{
		int length = RandomBoxLength;
		for (int i = 0; i < length; i++)
		{
			yield return RandomBox(i);
		}
	}

	public Dictionary<int, int> Speed()
	{
		return SpeedIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> SpeedIter()
	{
		int length = SpeedLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Speed(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetBonusRate(int key)
	{
		EnsureBonusRateCacheIfNeeded();
		if (!BonusRateCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetSpeed(int key)
	{
		EnsureSpeedCacheIfNeeded();
		if (!SpeedCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureBonusRateCacheIfNeeded()
	{
		if (BonusRateCache == null)
		{
			BonusRateCache = BonusRateIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureSpeedCacheIfNeeded()
	{
		if (SpeedCache == null)
		{
			SpeedCache = SpeedIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetBonusRateFrozenDict()
	{
		EnsureBonusRateCacheIfNeeded();
		return BonusRateCache;
	}

	public FrozenDictionary<int, int> GetSpeedFrozenDict()
	{
		EnsureSpeedCacheIfNeeded();
		return SpeedCache;
	}
}
