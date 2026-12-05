using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FloatArray : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ArrayFloatLength
	{
		get
		{
			int num = __p.__offset(4);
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

	public static FloatArray GetRootAsFloatArray(ByteBuffer _bb)
	{
		return GetRootAsFloatArray(_bb, default);
	}

	public static FloatArray GetRootAsFloatArray(ByteBuffer _bb, FloatArray obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FloatArray __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public float ArrayFloat(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetArrayFloatBytes()
	{
		return __p.__vector_as_span<float>(4, 4);
	}

	public float[] GetArrayFloatArray()
	{
		return __p.__vector_as_array<float>(4) ?? Array.Empty<float>();
	}

	public float[] ArrayFloat()
	{
		return GetArrayFloatArray();
	}

	public IEnumerable<float> ArrayFloatIter()
	{
		int length = ArrayFloatLength;
		for (int i = 0; i < length; i++)
		{
			yield return ArrayFloat(i);
		}
	}
}
