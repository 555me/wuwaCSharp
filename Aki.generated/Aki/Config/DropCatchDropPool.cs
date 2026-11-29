using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DropCatchDropPool : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? DropItemListCache;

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

	public int DropItemListLength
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

	public float DropInitPosX
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 9999f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float DropTimeInterval
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float DropPosInterval
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int TimeRangeLength
	{
		get
		{
			int num = __p.__offset(14);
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

	public static DropCatchDropPool GetRootAsDropCatchDropPool(ByteBuffer _bb)
	{
		return GetRootAsDropCatchDropPool(_bb, default);
	}

	public static DropCatchDropPool GetRootAsDropCatchDropPool(ByteBuffer _bb, DropCatchDropPool obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DropCatchDropPool __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? DropItemList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public float TimeRange(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetTimeRangeBytes()
	{
		return __p.__vector_as_span<float>(14, 4);
	}

	public float[] GetTimeRangeArray()
	{
		return __p.__vector_as_array<float>(14) ?? Array.Empty<float>();
	}

	public Dictionary<int, int> DropItemList()
	{
		return DropItemListIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> DropItemListIter()
	{
		int length = DropItemListLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = DropItemList(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public float[] TimeRange()
	{
		return GetTimeRangeArray();
	}

	public IEnumerable<float> TimeRangeIter()
	{
		int length = TimeRangeLength;
		for (int i = 0; i < length; i++)
		{
			yield return TimeRange(i);
		}
	}

	public int? GetDropItemList(int key)
	{
		EnsureDropItemListCacheIfNeeded();
		if (!DropItemListCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureDropItemListCacheIfNeeded()
	{
		if (DropItemListCache == null)
		{
			DropItemListCache = DropItemListIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetDropItemListFrozenDict()
	{
		EnsureDropItemListCacheIfNeeded();
		return DropItemListCache;
	}
}
