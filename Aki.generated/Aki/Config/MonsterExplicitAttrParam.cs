using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MonsterExplicitAttrParam : IFlatbufferObject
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

	public int IntParamListLength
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

	public static MonsterExplicitAttrParam GetRootAsMonsterExplicitAttrParam(ByteBuffer _bb)
	{
		return GetRootAsMonsterExplicitAttrParam(_bb, default);
	}

	public static MonsterExplicitAttrParam GetRootAsMonsterExplicitAttrParam(ByteBuffer _bb, MonsterExplicitAttrParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MonsterExplicitAttrParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int IntParamList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetIntParamListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetIntParamListArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int[] IntParamList()
	{
		return GetIntParamListArray();
	}

	public IEnumerable<int> IntParamListIter()
	{
		int length = IntParamListLength;
		for (int i = 0; i < length; i++)
		{
			yield return IntParamList(i);
		}
	}
}
