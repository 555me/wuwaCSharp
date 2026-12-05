using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RougeMiraclecreationColor : IFlatbufferObject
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

	public string NiaColor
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

	public string NiaNorColor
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

	public string NiaSelectColor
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

	public string NiaSelect1Color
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

	public string SmallBg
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

	public int Sort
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RougeMiraclecreationColor GetRootAsRougeMiraclecreationColor(ByteBuffer _bb)
	{
		return GetRootAsRougeMiraclecreationColor(_bb, default);
	}

	public static RougeMiraclecreationColor GetRootAsRougeMiraclecreationColor(ByteBuffer _bb, RougeMiraclecreationColor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RougeMiraclecreationColor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNiaColorBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNiaColorArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNiaNorColorBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetNiaNorColorArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNiaSelectColorBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetNiaSelectColorArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNiaSelect1ColorBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetNiaSelect1ColorArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSmallBgBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetSmallBgArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}
}
