using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MotorFightQuality : IFlatbufferObject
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

	public string SmallGridBg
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

	public string DetailCardBg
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

	public string BgColor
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

	public string DoorBuffGateBg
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

	public string DropBuffGateBg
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MotorFightQuality GetRootAsMotorFightQuality(ByteBuffer _bb)
	{
		return GetRootAsMotorFightQuality(_bb, default);
	}

	public static MotorFightQuality GetRootAsMotorFightQuality(ByteBuffer _bb, MotorFightQuality obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MotorFightQuality __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSmallGridBgBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSmallGridBgArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDetailCardBgBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetDetailCardBgArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgColorBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetBgColorArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDoorBuffGateBgBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetDoorBuffGateBgArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDropBuffGateBgBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetDropBuffGateBgArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}
}
