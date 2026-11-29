using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct LineCrossGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int GroupId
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

	public int NeedFinishGroupLength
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

	public int ChallengeListLength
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

	public string Name
	{
		get
		{
			int num = __p.__offset(10);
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

	public static LineCrossGroup GetRootAsLineCrossGroup(ByteBuffer _bb)
	{
		return GetRootAsLineCrossGroup(_bb, default);
	}

	public static LineCrossGroup GetRootAsLineCrossGroup(ByteBuffer _bb, LineCrossGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public LineCrossGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int NeedFinishGroup(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetNeedFinishGroupBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetNeedFinishGroupArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int ChallengeList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetChallengeListBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetChallengeListArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public int[] ChallengeList()
	{
		return GetChallengeListArray();
	}

	public IEnumerable<int> ChallengeListIter()
	{
		int length = ChallengeListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ChallengeList(i);
		}
	}

	public int[] NeedFinishGroup()
	{
		return GetNeedFinishGroupArray();
	}

	public IEnumerable<int> NeedFinishGroupIter()
	{
		int length = NeedFinishGroupLength;
		for (int i = 0; i < length; i++)
		{
			yield return NeedFinishGroup(i);
		}
	}
}
