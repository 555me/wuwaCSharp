using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct Shield : IFlatbufferObject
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

	public int Priority
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RefrenceAttribute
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

	public int AttributeType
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

	public int FormationPropValueType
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

	public int RefrenceTarget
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

	public int AttributeRateLength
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

	public int ValueLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static Shield GetRootAsShield(ByteBuffer _bb)
	{
		return GetRootAsShield(_bb, default);
	}

	public static Shield GetRootAsShield(ByteBuffer _bb, Shield obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Shield __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public float AttributeRate(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetAttributeRateBytes()
	{
		return __p.__vector_as_span<float>(16, 4);
	}

	public float[] GetAttributeRateArray()
	{
		return __p.__vector_as_array<float>(16) ?? Array.Empty<float>();
	}

	public float Value(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetValueBytes()
	{
		return __p.__vector_as_span<float>(18, 4);
	}

	public float[] GetValueArray()
	{
		return __p.__vector_as_array<float>(18) ?? Array.Empty<float>();
	}

	public float[] AttributeRate()
	{
		return GetAttributeRateArray();
	}

	public IEnumerable<float> AttributeRateIter()
	{
		int length = AttributeRateLength;
		for (int i = 0; i < length; i++)
		{
			yield return AttributeRate(i);
		}
	}

	public float[] Value()
	{
		return GetValueArray();
	}

	public IEnumerable<float> ValueIter()
	{
		int length = ValueLength;
		for (int i = 0; i < length; i++)
		{
			yield return Value(i);
		}
	}
}
