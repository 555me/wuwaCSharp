using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DiceGameScoreList : IFlatbufferObject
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

	public int ActivityIdListLength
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

	public int PointListLength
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

	public int Score
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DiceGameScoreList GetRootAsDiceGameScoreList(ByteBuffer _bb)
	{
		return GetRootAsDiceGameScoreList(_bb, default);
	}

	public static DiceGameScoreList GetRootAsDiceGameScoreList(ByteBuffer _bb, DiceGameScoreList obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DiceGameScoreList __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ActivityIdList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetActivityIdListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetActivityIdListArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int PointList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPointListBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetPointListArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int[] ActivityIdList()
	{
		return GetActivityIdListArray();
	}

	public IEnumerable<int> ActivityIdListIter()
	{
		int length = ActivityIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ActivityIdList(i);
		}
	}

	public int[] PointList()
	{
		return GetPointListArray();
	}

	public IEnumerable<int> PointListIter()
	{
		int length = PointListLength;
		for (int i = 0; i < length; i++)
		{
			yield return PointList(i);
		}
	}
}
