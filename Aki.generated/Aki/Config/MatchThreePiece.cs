using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MatchThreePiece : IFlatbufferObject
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

	public int BornComponentsLength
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

	public int EliminatesLength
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

	public int Energy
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

	public int Score
	{
		get
		{
			int num = __p.__offset(12);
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

	public static MatchThreePiece GetRootAsMatchThreePiece(ByteBuffer _bb)
	{
		return GetRootAsMatchThreePiece(_bb, default);
	}

	public static MatchThreePiece GetRootAsMatchThreePiece(ByteBuffer _bb, MatchThreePiece obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MatchThreePiece __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int BornComponents(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBornComponentsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetBornComponentsArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int Eliminates(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEliminatesBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetEliminatesArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int[] BornComponents()
	{
		return GetBornComponentsArray();
	}

	public IEnumerable<int> BornComponentsIter()
	{
		int length = BornComponentsLength;
		for (int i = 0; i < length; i++)
		{
			yield return BornComponents(i);
		}
	}

	public int[] Eliminates()
	{
		return GetEliminatesArray();
	}

	public IEnumerable<int> EliminatesIter()
	{
		int length = EliminatesLength;
		for (int i = 0; i < length; i++)
		{
			yield return Eliminates(i);
		}
	}
}
