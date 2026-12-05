using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhantomHandBook : IFlatbufferObject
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

	public string TypeDescrtption
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Intensity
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

	public string Place
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Title1
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Descrtption1
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Title2
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Descrtption2
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ScaleLength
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

	public int PositionLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RotatorLength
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

	public static PhantomHandBook GetRootAsPhantomHandBook(ByteBuffer _bb)
	{
		return GetRootAsPhantomHandBook(_bb, default);
	}

	public static PhantomHandBook GetRootAsPhantomHandBook(ByteBuffer _bb, PhantomHandBook obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhantomHandBook __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetTypeDescrtptionBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTypeDescrtptionArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIntensityBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetIntensityArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPlaceBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetPlaceArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitle1Bytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetTitle1Array()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescrtption1Bytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDescrtption1Array()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitle2Bytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetTitle2Array()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescrtption2Bytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetDescrtption2Array()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public float Scale(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetScaleBytes()
	{
		return __p.__vector_as_span<float>(22, 4);
	}

	public float[] GetScaleArray()
	{
		return __p.__vector_as_array<float>(22) ?? Array.Empty<float>();
	}

	public float Position(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetPositionBytes()
	{
		return __p.__vector_as_span<float>(24, 4);
	}

	public float[] GetPositionArray()
	{
		return __p.__vector_as_array<float>(24) ?? Array.Empty<float>();
	}

	public float Rotator(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetRotatorBytes()
	{
		return __p.__vector_as_span<float>(26, 4);
	}

	public float[] GetRotatorArray()
	{
		return __p.__vector_as_array<float>(26) ?? Array.Empty<float>();
	}

	public float[] Position()
	{
		return GetPositionArray();
	}

	public IEnumerable<float> PositionIter()
	{
		int length = PositionLength;
		for (int i = 0; i < length; i++)
		{
			yield return Position(i);
		}
	}

	public float[] Rotator()
	{
		return GetRotatorArray();
	}

	public IEnumerable<float> RotatorIter()
	{
		int length = RotatorLength;
		for (int i = 0; i < length; i++)
		{
			yield return Rotator(i);
		}
	}

	public float[] Scale()
	{
		return GetScaleArray();
	}

	public IEnumerable<float> ScaleIter()
	{
		int length = ScaleLength;
		for (int i = 0; i < length; i++)
		{
			yield return Scale(i);
		}
	}
}
