using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TrapDefenseBdDraw : IFlatbufferObject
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

	public int DrawMode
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

	public int BdWeightsLength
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

	public int QualityWeightLength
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

	public int MostBdBounusWeightLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TrapDefenseBdDraw GetRootAsTrapDefenseBdDraw(ByteBuffer _bb)
	{
		return GetRootAsTrapDefenseBdDraw(_bb, default);
	}

	public static TrapDefenseBdDraw GetRootAsTrapDefenseBdDraw(ByteBuffer _bb, TrapDefenseBdDraw obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TrapDefenseBdDraw __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IntArray? BdWeights(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int QualityWeight(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetQualityWeightBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetQualityWeightArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int MostBdBounusWeight(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMostBdBounusWeightBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetMostBdBounusWeightArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public IntArray[] BdWeights()
	{
		return BdWeightsIter().ToArray();
	}

	public IEnumerable<IntArray> BdWeightsIter()
	{
		int length = BdWeightsLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = BdWeights(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}

	public int[] MostBdBounusWeight()
	{
		return GetMostBdBounusWeightArray();
	}

	public IEnumerable<int> MostBdBounusWeightIter()
	{
		int length = MostBdBounusWeightLength;
		for (int i = 0; i < length; i++)
		{
			yield return MostBdBounusWeight(i);
		}
	}

	public int[] QualityWeight()
	{
		return GetQualityWeightArray();
	}

	public IEnumerable<int> QualityWeightIter()
	{
		int length = QualityWeightLength;
		for (int i = 0; i < length; i++)
		{
			yield return QualityWeight(i);
		}
	}
}
