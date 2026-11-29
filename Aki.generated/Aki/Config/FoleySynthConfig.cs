using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FoleySynthConfig : IFlatbufferObject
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

	public string Name
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Model1ConfigLength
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

	public int Model2ConfigLength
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

	public int Model2AccMaxCount
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 10;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Model2VelMaxCount
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 5;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static FoleySynthConfig GetRootAsFoleySynthConfig(ByteBuffer _bb)
	{
		return GetRootAsFoleySynthConfig(_bb, default);
	}

	public static FoleySynthConfig GetRootAsFoleySynthConfig(ByteBuffer _bb, FoleySynthConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FoleySynthConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public int Model1Config(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetModel1ConfigBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetModel1ConfigArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int Model2Config(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetModel2ConfigBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetModel2ConfigArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int[] Model1Config()
	{
		return GetModel1ConfigArray();
	}

	public IEnumerable<int> Model1ConfigIter()
	{
		int length = Model1ConfigLength;
		for (int i = 0; i < length; i++)
		{
			yield return Model1Config(i);
		}
	}

	public int[] Model2Config()
	{
		return GetModel2ConfigArray();
	}

	public IEnumerable<int> Model2ConfigIter()
	{
		int length = Model2ConfigLength;
		for (int i = 0; i < length; i++)
		{
			yield return Model2Config(i);
		}
	}
}
