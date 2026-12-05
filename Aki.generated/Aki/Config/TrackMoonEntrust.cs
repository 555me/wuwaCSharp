using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TrackMoonEntrust : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? CapacityMapCache;

	private FrozenDictionary<int, int>? ConsumeCache;

	private FrozenDictionary<int, int>? IdeaSuccRatioCache;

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

	public string Title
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

	public string Content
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

	public int UnlockCondition
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool Guaranteed
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int JumpType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int JumpParam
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

	public int CapacityMapLength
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

	public int ConsumeLength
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

	public int Star
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EntrustType
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int IdeaSuccRatioLength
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

	public int IdeaSuccMulLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AttributionSuccRatioLength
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

	public int AttributeMaxValue
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InvestLimit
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TrackMoonEntrust GetRootAsTrackMoonEntrust(ByteBuffer _bb)
	{
		return GetRootAsTrackMoonEntrust(_bb, default);
	}

	public static TrackMoonEntrust GetRootAsTrackMoonEntrust(ByteBuffer _bb, TrackMoonEntrust obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TrackMoonEntrust __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTitleBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTitleArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetContentBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetContentArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public DicIntInt? CapacityMap(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? Consume(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? IdeaSuccRatio(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int IdeaSuccMul(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetIdeaSuccMulBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetIdeaSuccMulArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public int AttributionSuccRatio(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAttributionSuccRatioBytes()
	{
		return __p.__vector_as_span<int>(30, 4);
	}

	public int[] GetAttributionSuccRatioArray()
	{
		return __p.__vector_as_array<int>(30) ?? Array.Empty<int>();
	}

	public int[] AttributionSuccRatio()
	{
		return GetAttributionSuccRatioArray();
	}

	public IEnumerable<int> AttributionSuccRatioIter()
	{
		int length = AttributionSuccRatioLength;
		for (int i = 0; i < length; i++)
		{
			yield return AttributionSuccRatio(i);
		}
	}

	public Dictionary<int, int> CapacityMap()
	{
		return CapacityMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> CapacityMapIter()
	{
		int length = CapacityMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = CapacityMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> Consume()
	{
		return ConsumeIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ConsumeIter()
	{
		int length = ConsumeLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Consume(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] IdeaSuccMul()
	{
		return GetIdeaSuccMulArray();
	}

	public IEnumerable<int> IdeaSuccMulIter()
	{
		int length = IdeaSuccMulLength;
		for (int i = 0; i < length; i++)
		{
			yield return IdeaSuccMul(i);
		}
	}

	public Dictionary<int, int> IdeaSuccRatio()
	{
		return IdeaSuccRatioIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> IdeaSuccRatioIter()
	{
		int length = IdeaSuccRatioLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = IdeaSuccRatio(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetCapacityMap(int key)
	{
		EnsureCapacityMapCacheIfNeeded();
		if (!CapacityMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetConsume(int key)
	{
		EnsureConsumeCacheIfNeeded();
		if (!ConsumeCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetIdeaSuccRatio(int key)
	{
		EnsureIdeaSuccRatioCacheIfNeeded();
		if (!IdeaSuccRatioCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureCapacityMapCacheIfNeeded()
	{
		if (CapacityMapCache == null)
		{
			CapacityMapCache = CapacityMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureConsumeCacheIfNeeded()
	{
		if (ConsumeCache == null)
		{
			ConsumeCache = ConsumeIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureIdeaSuccRatioCacheIfNeeded()
	{
		if (IdeaSuccRatioCache == null)
		{
			IdeaSuccRatioCache = IdeaSuccRatioIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetCapacityMapFrozenDict()
	{
		EnsureCapacityMapCacheIfNeeded();
		return CapacityMapCache;
	}

	public FrozenDictionary<int, int> GetConsumeFrozenDict()
	{
		EnsureConsumeCacheIfNeeded();
		return ConsumeCache;
	}

	public FrozenDictionary<int, int> GetIdeaSuccRatioFrozenDict()
	{
		EnsureIdeaSuccRatioCacheIfNeeded();
		return IdeaSuccRatioCache;
	}
}
