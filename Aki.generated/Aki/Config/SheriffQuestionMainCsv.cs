using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SheriffQuestionMainCsv : IFlatbufferObject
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

	public string Remark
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

	public int ClueIdsLength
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

	public string QuestionConfigs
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

	public static SheriffQuestionMainCsv GetRootAsSheriffQuestionMainCsv(ByteBuffer _bb)
	{
		return GetRootAsSheriffQuestionMainCsv(_bb, default);
	}

	public static SheriffQuestionMainCsv GetRootAsSheriffQuestionMainCsv(ByteBuffer _bb, SheriffQuestionMainCsv obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SheriffQuestionMainCsv __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRemarkBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetRemarkArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public int ClueIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetClueIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetClueIdsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public Span<byte> GetQuestionConfigsBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetQuestionConfigsArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public int[] ClueIds()
	{
		return GetClueIdsArray();
	}

	public IEnumerable<int> ClueIdsIter()
	{
		int length = ClueIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ClueIds(i);
		}
	}
}
