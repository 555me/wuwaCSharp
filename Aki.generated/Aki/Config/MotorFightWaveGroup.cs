using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MotorFightWaveGroup : IFlatbufferObject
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

	public int WaveIdsLength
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

	public int GroupType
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

	public int GroupLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 30000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BossFightTime
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 30000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BossFightDistance
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 3000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AttrRateLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DamageIdsLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int Amplify
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 10000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MotorFightWaveGroup GetRootAsMotorFightWaveGroup(ByteBuffer _bb)
	{
		return GetRootAsMotorFightWaveGroup(_bb, default);
	}

	public static MotorFightWaveGroup GetRootAsMotorFightWaveGroup(ByteBuffer _bb, MotorFightWaveGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MotorFightWaveGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int WaveIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWaveIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetWaveIdsArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int AttrRate(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAttrRateBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetAttrRateArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int DamageIds(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDamageIdsBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetDamageIdsArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int[] AttrRate()
	{
		return GetAttrRateArray();
	}

	public IEnumerable<int> AttrRateIter()
	{
		int length = AttrRateLength;
		for (int i = 0; i < length; i++)
		{
			yield return AttrRate(i);
		}
	}

	public int[] DamageIds()
	{
		return GetDamageIdsArray();
	}

	public IEnumerable<int> DamageIdsIter()
	{
		int length = DamageIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return DamageIds(i);
		}
	}

	public int[] WaveIds()
	{
		return GetWaveIdsArray();
	}

	public IEnumerable<int> WaveIdsIter()
	{
		int length = WaveIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return WaveIds(i);
		}
	}
}
