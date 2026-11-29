using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct HeadIconEnergyBar : IFlatbufferObject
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

	public int Type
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

	public int AttributeId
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

	public string PrefabPath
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

	public float EffectCd
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool PlayIncreaseEffect
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool PlayDecreaseEffect
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool FormationVisible
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ParamsLength
	{
		get
		{
			int num = __p.__offset(20);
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

	public static HeadIconEnergyBar GetRootAsHeadIconEnergyBar(ByteBuffer _bb)
	{
		return GetRootAsHeadIconEnergyBar(_bb, default);
	}

	public static HeadIconEnergyBar GetRootAsHeadIconEnergyBar(ByteBuffer _bb, HeadIconEnergyBar obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public HeadIconEnergyBar __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPrefabPathBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetPrefabPathArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public int Params(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetParamsBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetParamsArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int[] Params()
	{
		return GetParamsArray();
	}

	public IEnumerable<int> ParamsIter()
	{
		int length = ParamsLength;
		for (int i = 0; i < length; i++)
		{
			yield return Params(i);
		}
	}
}
