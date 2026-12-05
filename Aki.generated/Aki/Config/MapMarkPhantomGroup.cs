using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MapMarkPhantomGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MarkId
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

	public int ShowRangeLength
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

	public int ShowPhantomLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MapMarkPhantomGroup GetRootAsMapMarkPhantomGroup(ByteBuffer _bb)
	{
		return GetRootAsMapMarkPhantomGroup(_bb, default);
	}

	public static MapMarkPhantomGroup GetRootAsMapMarkPhantomGroup(ByteBuffer _bb, MapMarkPhantomGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MapMarkPhantomGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ShowRange(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowRangeBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetShowRangeArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int ShowPhantom(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowPhantomBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetShowPhantomArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int[] ShowPhantom()
	{
		return GetShowPhantomArray();
	}

	public IEnumerable<int> ShowPhantomIter()
	{
		int length = ShowPhantomLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShowPhantom(i);
		}
	}

	public int[] ShowRange()
	{
		return GetShowRangeArray();
	}

	public IEnumerable<int> ShowRangeIter()
	{
		int length = ShowRangeLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShowRange(i);
		}
	}
}
