using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ResonanceAmplification : IFlatbufferObject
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

	public int Attr
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 7;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LifeSeatBoostFactorLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ResonanceAmplification GetRootAsResonanceAmplification(ByteBuffer _bb)
	{
		return GetRootAsResonanceAmplification(_bb, default);
	}

	public static ResonanceAmplification GetRootAsResonanceAmplification(ByteBuffer _bb, ResonanceAmplification obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ResonanceAmplification __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public float LifeSeatBoostFactor(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetLifeSeatBoostFactorBytes()
	{
		return __p.__vector_as_span<float>(8, 4);
	}

	public float[] GetLifeSeatBoostFactorArray()
	{
		return __p.__vector_as_array<float>(8) ?? Array.Empty<float>();
	}

	public float[] LifeSeatBoostFactor()
	{
		return GetLifeSeatBoostFactorArray();
	}

	public IEnumerable<float> LifeSeatBoostFactorIter()
	{
		int length = LifeSeatBoostFactorLength;
		for (int i = 0; i < length; i++)
		{
			yield return LifeSeatBoostFactor(i);
		}
	}
}
