using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MechaModelStuntInfo : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? DefaultDynamicStuntsCache;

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

	public int FreeStuntsLength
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

	public int DynamicStuntsLength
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

	public int DefaultFreeStuntsLength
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

	public int DefaultDynamicStuntsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MechaModelStuntInfo GetRootAsMechaModelStuntInfo(ByteBuffer _bb)
	{
		return GetRootAsMechaModelStuntInfo(_bb, default);
	}

	public static MechaModelStuntInfo GetRootAsMechaModelStuntInfo(ByteBuffer _bb, MechaModelStuntInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MechaModelStuntInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int FreeStunts(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFreeStuntsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetFreeStuntsArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int DynamicStunts(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDynamicStuntsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetDynamicStuntsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int DefaultFreeStunts(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDefaultFreeStuntsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetDefaultFreeStuntsArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public DicIntInt? DefaultDynamicStunts(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> DefaultDynamicStunts()
	{
		return DefaultDynamicStuntsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> DefaultDynamicStuntsIter()
	{
		int length = DefaultDynamicStuntsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = DefaultDynamicStunts(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] DefaultFreeStunts()
	{
		return GetDefaultFreeStuntsArray();
	}

	public IEnumerable<int> DefaultFreeStuntsIter()
	{
		int length = DefaultFreeStuntsLength;
		for (int i = 0; i < length; i++)
		{
			yield return DefaultFreeStunts(i);
		}
	}

	public int[] DynamicStunts()
	{
		return GetDynamicStuntsArray();
	}

	public IEnumerable<int> DynamicStuntsIter()
	{
		int length = DynamicStuntsLength;
		for (int i = 0; i < length; i++)
		{
			yield return DynamicStunts(i);
		}
	}

	public int[] FreeStunts()
	{
		return GetFreeStuntsArray();
	}

	public IEnumerable<int> FreeStuntsIter()
	{
		int length = FreeStuntsLength;
		for (int i = 0; i < length; i++)
		{
			yield return FreeStunts(i);
		}
	}

	public int? GetDefaultDynamicStunts(int key)
	{
		EnsureDefaultDynamicStuntsCacheIfNeeded();
		if (!DefaultDynamicStuntsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureDefaultDynamicStuntsCacheIfNeeded()
	{
		if (DefaultDynamicStuntsCache == null)
		{
			DefaultDynamicStuntsCache = DefaultDynamicStuntsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetDefaultDynamicStuntsFrozenDict()
	{
		EnsureDefaultDynamicStuntsCacheIfNeeded();
		return DefaultDynamicStuntsCache;
	}
}
