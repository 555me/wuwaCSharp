using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ConditionalAccessPath : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ConditionalIndexCache;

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

	public bool IsComposite
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Description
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

	public int ConditionalIndexLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ConditionalAccessPath GetRootAsConditionalAccessPath(ByteBuffer _bb)
	{
		return GetRootAsConditionalAccessPath(_bb, default);
	}

	public static ConditionalAccessPath GetRootAsConditionalAccessPath(ByteBuffer _bb, ConditionalAccessPath obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ConditionalAccessPath __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public DicIntInt? ConditionalIndex(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> ConditionalIndex()
	{
		return ConditionalIndexIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ConditionalIndexIter()
	{
		int length = ConditionalIndexLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ConditionalIndex(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetConditionalIndex(int key)
	{
		EnsureConditionalIndexCacheIfNeeded();
		if (!ConditionalIndexCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureConditionalIndexCacheIfNeeded()
	{
		if (ConditionalIndexCache == null)
		{
			ConditionalIndexCache = ConditionalIndexIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetConditionalIndexFrozenDict()
	{
		EnsureConditionalIndexCacheIfNeeded();
		return ConditionalIndexCache;
	}
}
