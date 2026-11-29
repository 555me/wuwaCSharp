using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FishingQteConfig : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? CursorSpeedCache;

	private FrozenDictionary<int, int>? PerfectAppearRateCache;

	private FrozenDictionary<int, int>? RouletteRotateSpeedCache;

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

	public string Comment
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

	public int RandomAreaLength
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

	public int InvalidAreaLength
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

	public int MaxScore
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 100;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HitAreaScore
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

	public int PerfectSize
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PerfectAppearRateLength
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

	public int PerfectScore
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CursorSpeedLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int HitColdTime
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 100;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ScoreUp
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MultiBoxGroup
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HiddenIntervalLength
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

	public int RouletteRotateSpeedLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MistakeScore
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

	public bool IsAnticlockwise
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int RefreshType
	{
		get
		{
			int num = __p.__offset(38);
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

	public static FishingQteConfig GetRootAsFishingQteConfig(ByteBuffer _bb)
	{
		return GetRootAsFishingQteConfig(_bb, default);
	}

	public static FishingQteConfig GetRootAsFishingQteConfig(ByteBuffer _bb, FishingQteConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FishingQteConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCommentBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetCommentArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public int RandomArea(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRandomAreaBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetRandomAreaArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public IntArray? InvalidArea(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? PerfectAppearRate(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? CursorSpeed(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public float HiddenInterval(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetHiddenIntervalBytes()
	{
		return __p.__vector_as_span<float>(30, 4);
	}

	public float[] GetHiddenIntervalArray()
	{
		return __p.__vector_as_array<float>(30) ?? Array.Empty<float>();
	}

	public DicIntInt? RouletteRotateSpeed(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> CursorSpeed()
	{
		return CursorSpeedIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> CursorSpeedIter()
	{
		int length = CursorSpeedLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = CursorSpeed(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public float[] HiddenInterval()
	{
		return GetHiddenIntervalArray();
	}

	public IEnumerable<float> HiddenIntervalIter()
	{
		int length = HiddenIntervalLength;
		for (int i = 0; i < length; i++)
		{
			yield return HiddenInterval(i);
		}
	}

	public IntArray[] InvalidArea()
	{
		return InvalidAreaIter().ToArray();
	}

	public IEnumerable<IntArray> InvalidAreaIter()
	{
		int length = InvalidAreaLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = InvalidArea(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}

	public Dictionary<int, int> PerfectAppearRate()
	{
		return PerfectAppearRateIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> PerfectAppearRateIter()
	{
		int length = PerfectAppearRateLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = PerfectAppearRate(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] RandomArea()
	{
		return GetRandomAreaArray();
	}

	public IEnumerable<int> RandomAreaIter()
	{
		int length = RandomAreaLength;
		for (int i = 0; i < length; i++)
		{
			yield return RandomArea(i);
		}
	}

	public Dictionary<int, int> RouletteRotateSpeed()
	{
		return RouletteRotateSpeedIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> RouletteRotateSpeedIter()
	{
		int length = RouletteRotateSpeedLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = RouletteRotateSpeed(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetCursorSpeed(int key)
	{
		EnsureCursorSpeedCacheIfNeeded();
		if (!CursorSpeedCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetPerfectAppearRate(int key)
	{
		EnsurePerfectAppearRateCacheIfNeeded();
		if (!PerfectAppearRateCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetRouletteRotateSpeed(int key)
	{
		EnsureRouletteRotateSpeedCacheIfNeeded();
		if (!RouletteRotateSpeedCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureCursorSpeedCacheIfNeeded()
	{
		if (CursorSpeedCache == null)
		{
			CursorSpeedCache = CursorSpeedIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsurePerfectAppearRateCacheIfNeeded()
	{
		if (PerfectAppearRateCache == null)
		{
			PerfectAppearRateCache = PerfectAppearRateIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureRouletteRotateSpeedCacheIfNeeded()
	{
		if (RouletteRotateSpeedCache == null)
		{
			RouletteRotateSpeedCache = RouletteRotateSpeedIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetCursorSpeedFrozenDict()
	{
		EnsureCursorSpeedCacheIfNeeded();
		return CursorSpeedCache;
	}

	public FrozenDictionary<int, int> GetPerfectAppearRateFrozenDict()
	{
		EnsurePerfectAppearRateCacheIfNeeded();
		return PerfectAppearRateCache;
	}

	public FrozenDictionary<int, int> GetRouletteRotateSpeedFrozenDict()
	{
		EnsureRouletteRotateSpeedCacheIfNeeded();
		return RouletteRotateSpeedCache;
	}
}
