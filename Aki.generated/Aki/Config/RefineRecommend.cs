using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RefineRecommend : IFlatbufferObject
{
	private Table __p;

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

	public int Cost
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

	public int FetterArrayLength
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

	public int PropertyArrayLength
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

	public static RefineRecommend GetRootAsRefineRecommend(ByteBuffer _bb)
	{
		return GetRootAsRefineRecommend(_bb, default);
	}

	public static RefineRecommend GetRootAsRefineRecommend(ByteBuffer _bb, RefineRecommend obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RefineRecommend __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int FetterArray(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFetterArrayBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetFetterArrayArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int PropertyArray(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPropertyArrayBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetPropertyArrayArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int[] FetterArray()
	{
		return GetFetterArrayArray();
	}

	public IEnumerable<int> FetterArrayIter()
	{
		int length = FetterArrayLength;
		for (int i = 0; i < length; i++)
		{
			yield return FetterArray(i);
		}
	}

	public int[] PropertyArray()
	{
		return GetPropertyArrayArray();
	}

	public IEnumerable<int> PropertyArrayIter()
	{
		int length = PropertyArrayLength;
		for (int i = 0; i < length; i++)
		{
			yield return PropertyArray(i);
		}
	}
}
