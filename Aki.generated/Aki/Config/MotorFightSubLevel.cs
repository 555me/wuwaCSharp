using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MotorFightSubLevel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int SubLevelId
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

	public int SubLevelType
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

	public int WaveGroupIdsLength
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

	public int PreSegmentId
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

	public int MobilePreSegmentId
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

	public int PreSegmentLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SegmentId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MobileSegmentId
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float WorldSpeedMultiply
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 10000f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float BornDistance
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 10000f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float DistanceToNext
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 10000f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int LevelAttrRateLength
	{
		get
		{
			int num = __p.__offset(26);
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

	public static MotorFightSubLevel GetRootAsMotorFightSubLevel(ByteBuffer _bb)
	{
		return GetRootAsMotorFightSubLevel(_bb, default);
	}

	public static MotorFightSubLevel GetRootAsMotorFightSubLevel(ByteBuffer _bb, MotorFightSubLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MotorFightSubLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int WaveGroupIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWaveGroupIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetWaveGroupIdsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int LevelAttrRate(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLevelAttrRateBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetLevelAttrRateArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public int[] LevelAttrRate()
	{
		return GetLevelAttrRateArray();
	}

	public IEnumerable<int> LevelAttrRateIter()
	{
		int length = LevelAttrRateLength;
		for (int i = 0; i < length; i++)
		{
			yield return LevelAttrRate(i);
		}
	}

	public int[] WaveGroupIds()
	{
		return GetWaveGroupIdsArray();
	}

	public IEnumerable<int> WaveGroupIdsIter()
	{
		int length = WaveGroupIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return WaveGroupIds(i);
		}
	}
}
