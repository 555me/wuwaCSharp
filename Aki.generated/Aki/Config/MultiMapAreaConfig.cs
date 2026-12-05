using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MultiMapAreaConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Block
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

	public int MultiMapListLength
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

	public int MultiMapRangeListLength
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

	public int MapConfigId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 8;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int GravityFlip
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MultiMapAreaConfig GetRootAsMultiMapAreaConfig(ByteBuffer _bb)
	{
		return GetRootAsMultiMapAreaConfig(_bb, default);
	}

	public static MultiMapAreaConfig GetRootAsMultiMapAreaConfig(ByteBuffer _bb, MultiMapAreaConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MultiMapAreaConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIdBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetIdArray()
	{
		return __p.__vector_as_array<byte>(4) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBlockBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBlockArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public int MultiMapList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMultiMapListBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetMultiMapListArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public IntArray? MultiMapRangeList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] MultiMapList()
	{
		return GetMultiMapListArray();
	}

	public IEnumerable<int> MultiMapListIter()
	{
		int length = MultiMapListLength;
		for (int i = 0; i < length; i++)
		{
			yield return MultiMapList(i);
		}
	}

	public IntArray[] MultiMapRangeList()
	{
		return MultiMapRangeListIter().ToArray();
	}

	public IEnumerable<IntArray> MultiMapRangeListIter()
	{
		int length = MultiMapRangeListLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = MultiMapRangeList(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}
}
