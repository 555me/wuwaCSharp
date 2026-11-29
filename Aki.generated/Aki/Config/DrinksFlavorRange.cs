using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DrinksFlavorRange : IFlatbufferObject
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

	public int FlavorGroupId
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

	public int FlavorTypeRef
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

	public int FlavorValuesLength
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

	public int FlavorLikeValueLength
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

	public string Desc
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DrinksFlavorRange GetRootAsDrinksFlavorRange(ByteBuffer _bb)
	{
		return GetRootAsDrinksFlavorRange(_bb, default);
	}

	public static DrinksFlavorRange GetRootAsDrinksFlavorRange(ByteBuffer _bb, DrinksFlavorRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DrinksFlavorRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int FlavorValues(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFlavorValuesBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetFlavorValuesArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int FlavorLikeValue(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFlavorLikeValueBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetFlavorLikeValueArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public int[] FlavorLikeValue()
	{
		return GetFlavorLikeValueArray();
	}

	public IEnumerable<int> FlavorLikeValueIter()
	{
		int length = FlavorLikeValueLength;
		for (int i = 0; i < length; i++)
		{
			yield return FlavorLikeValue(i);
		}
	}

	public int[] FlavorValues()
	{
		return GetFlavorValuesArray();
	}

	public IEnumerable<int> FlavorValuesIter()
	{
		int length = FlavorValuesLength;
		for (int i = 0; i < length; i++)
		{
			yield return FlavorValues(i);
		}
	}
}
