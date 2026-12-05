using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PerformanceCondition : IFlatbufferObject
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

	public int WaterHeightLength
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

	public int StandingNormalZLength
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

	public int DisableTagsLength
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

	public int RadiusLength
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

	public static PerformanceCondition GetRootAsPerformanceCondition(ByteBuffer _bb)
	{
		return GetRootAsPerformanceCondition(_bb, default);
	}

	public static PerformanceCondition GetRootAsPerformanceCondition(ByteBuffer _bb, PerformanceCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PerformanceCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public float WaterHeight(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetWaterHeightBytes()
	{
		return __p.__vector_as_span<float>(6, 4);
	}

	public float[] GetWaterHeightArray()
	{
		return __p.__vector_as_array<float>(6) ?? Array.Empty<float>();
	}

	public float StandingNormalZ(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetStandingNormalZBytes()
	{
		return __p.__vector_as_span<float>(8, 4);
	}

	public float[] GetStandingNormalZArray()
	{
		return __p.__vector_as_array<float>(8) ?? Array.Empty<float>();
	}

	public GameplayTagArray? DisableTags(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(GameplayTagArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public float Radius(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetRadiusBytes()
	{
		return __p.__vector_as_span<float>(12, 4);
	}

	public float[] GetRadiusArray()
	{
		return __p.__vector_as_array<float>(12) ?? Array.Empty<float>();
	}

	public GameplayTagArray[] DisableTags()
	{
		return DisableTagsIter().ToArray();
	}

	public IEnumerable<GameplayTagArray> DisableTagsIter()
	{
		int length = DisableTagsLength;
		for (int i = 0; i < length; i++)
		{
			GameplayTagArray? gameplayTagArray = DisableTags(i);
			if (gameplayTagArray.HasValue)
			{
				yield return gameplayTagArray.Value;
			}
		}
	}

	public float[] Radius()
	{
		return GetRadiusArray();
	}

	public IEnumerable<float> RadiusIter()
	{
		int length = RadiusLength;
		for (int i = 0; i < length; i++)
		{
			yield return Radius(i);
		}
	}

	public float[] StandingNormalZ()
	{
		return GetStandingNormalZArray();
	}

	public IEnumerable<float> StandingNormalZIter()
	{
		int length = StandingNormalZLength;
		for (int i = 0; i < length; i++)
		{
			yield return StandingNormalZ(i);
		}
	}

	public float[] WaterHeight()
	{
		return GetWaterHeightArray();
	}

	public IEnumerable<float> WaterHeightIter()
	{
		int length = WaterHeightLength;
		for (int i = 0; i < length; i++)
		{
			yield return WaterHeight(i);
		}
	}
}
