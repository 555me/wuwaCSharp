using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SeasonWeather : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? NextSeasonWeightsCache;

	private FrozenDictionary<int, string>? TransitionCurvesCache;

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

	public int Duration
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

	public int UnlockCondition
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

	public string SmallIcon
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

	public string BigIcon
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

	public string ListBg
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

	public string ProgressBarColor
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

	public int NextSeasonWeightsLength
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

	public int TransitionCurvesLength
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

	public string Name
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

	public string Description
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

	public int SortId
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MpcValue
	{
		get
		{
			int num = __p.__offset(28);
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

	public static SeasonWeather GetRootAsSeasonWeather(ByteBuffer _bb)
	{
		return GetRootAsSeasonWeather(_bb, default);
	}

	public static SeasonWeather GetRootAsSeasonWeather(ByteBuffer _bb, SeasonWeather obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SeasonWeather __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSmallIconBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetSmallIconArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBigIconBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetBigIconArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetListBgBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetListBgArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetProgressBarColorBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetProgressBarColorArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public DicIntInt? NextSeasonWeights(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntString? TransitionCurves(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Dictionary<int, int> NextSeasonWeights()
	{
		return NextSeasonWeightsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> NextSeasonWeightsIter()
	{
		int length = NextSeasonWeightsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = NextSeasonWeights(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, string> TransitionCurves()
	{
		return TransitionCurvesIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> TransitionCurvesIter()
	{
		int length = TransitionCurvesLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = TransitionCurves(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public int? GetNextSeasonWeights(int key)
	{
		EnsureNextSeasonWeightsCacheIfNeeded();
		if (!NextSeasonWeightsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetTransitionCurves(int key)
	{
		EnsureTransitionCurvesCacheIfNeeded();
		if (!TransitionCurvesCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureNextSeasonWeightsCacheIfNeeded()
	{
		if (NextSeasonWeightsCache == null)
		{
			NextSeasonWeightsCache = NextSeasonWeightsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureTransitionCurvesCacheIfNeeded()
	{
		if (TransitionCurvesCache == null)
		{
			TransitionCurvesCache = TransitionCurvesIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetNextSeasonWeightsFrozenDict()
	{
		EnsureNextSeasonWeightsCacheIfNeeded();
		return NextSeasonWeightsCache;
	}

	public FrozenDictionary<int, string> GetTransitionCurvesFrozenDict()
	{
		EnsureTransitionCurvesCacheIfNeeded();
		return TransitionCurvesCache;
	}
}
