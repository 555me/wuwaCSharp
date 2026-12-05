using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct LevelCustomPrimitiveData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PbDataId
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

	public int CustomPrimitiveDataIndex0Length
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

	public int CustomPrimitiveDataIndex1Length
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

	public int CustomPrimitiveDataIndex2Length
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

	public int CustomPrimitiveDataIndex3Length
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

	public int CustomPrimitiveDataIndex4Length
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CustomPrimitiveDataIndex5Length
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

	public int CustomPrimitiveDataIndex6Length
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

	public int CustomPrimitiveDataIndex7Length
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

	public int CustomPrimitiveDataIndex8Length
	{
		get
		{
			int num = __p.__offset(22);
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

	public static LevelCustomPrimitiveData GetRootAsLevelCustomPrimitiveData(ByteBuffer _bb)
	{
		return GetRootAsLevelCustomPrimitiveData(_bb, default);
	}

	public static LevelCustomPrimitiveData GetRootAsLevelCustomPrimitiveData(ByteBuffer _bb, LevelCustomPrimitiveData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public LevelCustomPrimitiveData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public float CustomPrimitiveDataIndex0(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCustomPrimitiveDataIndex0Bytes()
	{
		return __p.__vector_as_span<float>(6, 4);
	}

	public float[] GetCustomPrimitiveDataIndex0Array()
	{
		return __p.__vector_as_array<float>(6) ?? Array.Empty<float>();
	}

	public float CustomPrimitiveDataIndex1(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCustomPrimitiveDataIndex1Bytes()
	{
		return __p.__vector_as_span<float>(8, 4);
	}

	public float[] GetCustomPrimitiveDataIndex1Array()
	{
		return __p.__vector_as_array<float>(8) ?? Array.Empty<float>();
	}

	public float CustomPrimitiveDataIndex2(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCustomPrimitiveDataIndex2Bytes()
	{
		return __p.__vector_as_span<float>(10, 4);
	}

	public float[] GetCustomPrimitiveDataIndex2Array()
	{
		return __p.__vector_as_array<float>(10) ?? Array.Empty<float>();
	}

	public float CustomPrimitiveDataIndex3(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCustomPrimitiveDataIndex3Bytes()
	{
		return __p.__vector_as_span<float>(12, 4);
	}

	public float[] GetCustomPrimitiveDataIndex3Array()
	{
		return __p.__vector_as_array<float>(12) ?? Array.Empty<float>();
	}

	public float CustomPrimitiveDataIndex4(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCustomPrimitiveDataIndex4Bytes()
	{
		return __p.__vector_as_span<float>(14, 4);
	}

	public float[] GetCustomPrimitiveDataIndex4Array()
	{
		return __p.__vector_as_array<float>(14) ?? Array.Empty<float>();
	}

	public float CustomPrimitiveDataIndex5(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCustomPrimitiveDataIndex5Bytes()
	{
		return __p.__vector_as_span<float>(16, 4);
	}

	public float[] GetCustomPrimitiveDataIndex5Array()
	{
		return __p.__vector_as_array<float>(16) ?? Array.Empty<float>();
	}

	public float CustomPrimitiveDataIndex6(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCustomPrimitiveDataIndex6Bytes()
	{
		return __p.__vector_as_span<float>(18, 4);
	}

	public float[] GetCustomPrimitiveDataIndex6Array()
	{
		return __p.__vector_as_array<float>(18) ?? Array.Empty<float>();
	}

	public float CustomPrimitiveDataIndex7(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCustomPrimitiveDataIndex7Bytes()
	{
		return __p.__vector_as_span<float>(20, 4);
	}

	public float[] GetCustomPrimitiveDataIndex7Array()
	{
		return __p.__vector_as_array<float>(20) ?? Array.Empty<float>();
	}

	public float CustomPrimitiveDataIndex8(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCustomPrimitiveDataIndex8Bytes()
	{
		return __p.__vector_as_span<float>(22, 4);
	}

	public float[] GetCustomPrimitiveDataIndex8Array()
	{
		return __p.__vector_as_array<float>(22) ?? Array.Empty<float>();
	}

	public float[] CustomPrimitiveDataIndex0()
	{
		return GetCustomPrimitiveDataIndex0Array();
	}

	public IEnumerable<float> CustomPrimitiveDataIndex0Iter()
	{
		int length = CustomPrimitiveDataIndex0Length;
		for (int i = 0; i < length; i++)
		{
			yield return CustomPrimitiveDataIndex0(i);
		}
	}

	public float[] CustomPrimitiveDataIndex1()
	{
		return GetCustomPrimitiveDataIndex1Array();
	}

	public IEnumerable<float> CustomPrimitiveDataIndex1Iter()
	{
		int length = CustomPrimitiveDataIndex1Length;
		for (int i = 0; i < length; i++)
		{
			yield return CustomPrimitiveDataIndex1(i);
		}
	}

	public float[] CustomPrimitiveDataIndex2()
	{
		return GetCustomPrimitiveDataIndex2Array();
	}

	public IEnumerable<float> CustomPrimitiveDataIndex2Iter()
	{
		int length = CustomPrimitiveDataIndex2Length;
		for (int i = 0; i < length; i++)
		{
			yield return CustomPrimitiveDataIndex2(i);
		}
	}

	public float[] CustomPrimitiveDataIndex3()
	{
		return GetCustomPrimitiveDataIndex3Array();
	}

	public IEnumerable<float> CustomPrimitiveDataIndex3Iter()
	{
		int length = CustomPrimitiveDataIndex3Length;
		for (int i = 0; i < length; i++)
		{
			yield return CustomPrimitiveDataIndex3(i);
		}
	}

	public float[] CustomPrimitiveDataIndex4()
	{
		return GetCustomPrimitiveDataIndex4Array();
	}

	public IEnumerable<float> CustomPrimitiveDataIndex4Iter()
	{
		int length = CustomPrimitiveDataIndex4Length;
		for (int i = 0; i < length; i++)
		{
			yield return CustomPrimitiveDataIndex4(i);
		}
	}

	public float[] CustomPrimitiveDataIndex5()
	{
		return GetCustomPrimitiveDataIndex5Array();
	}

	public IEnumerable<float> CustomPrimitiveDataIndex5Iter()
	{
		int length = CustomPrimitiveDataIndex5Length;
		for (int i = 0; i < length; i++)
		{
			yield return CustomPrimitiveDataIndex5(i);
		}
	}

	public float[] CustomPrimitiveDataIndex6()
	{
		return GetCustomPrimitiveDataIndex6Array();
	}

	public IEnumerable<float> CustomPrimitiveDataIndex6Iter()
	{
		int length = CustomPrimitiveDataIndex6Length;
		for (int i = 0; i < length; i++)
		{
			yield return CustomPrimitiveDataIndex6(i);
		}
	}

	public float[] CustomPrimitiveDataIndex7()
	{
		return GetCustomPrimitiveDataIndex7Array();
	}

	public IEnumerable<float> CustomPrimitiveDataIndex7Iter()
	{
		int length = CustomPrimitiveDataIndex7Length;
		for (int i = 0; i < length; i++)
		{
			yield return CustomPrimitiveDataIndex7(i);
		}
	}

	public float[] CustomPrimitiveDataIndex8()
	{
		return GetCustomPrimitiveDataIndex8Array();
	}

	public IEnumerable<float> CustomPrimitiveDataIndex8Iter()
	{
		int length = CustomPrimitiveDataIndex8Length;
		for (int i = 0; i < length; i++)
		{
			yield return CustomPrimitiveDataIndex8(i);
		}
	}
}
