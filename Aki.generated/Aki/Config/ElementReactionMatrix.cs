using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ElementReactionMatrix : IFlatbufferObject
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

	public int ElementReactionListLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ElementReactionMatrix GetRootAsElementReactionMatrix(ByteBuffer _bb)
	{
		return GetRootAsElementReactionMatrix(_bb, default);
	}

	public static ElementReactionMatrix GetRootAsElementReactionMatrix(ByteBuffer _bb, ElementReactionMatrix obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ElementReactionMatrix __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ElementReactionList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetElementReactionListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetElementReactionListArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int[] ElementReactionList()
	{
		return GetElementReactionListArray();
	}

	public IEnumerable<int> ElementReactionListIter()
	{
		int length = ElementReactionListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ElementReactionList(i);
		}
	}
}
