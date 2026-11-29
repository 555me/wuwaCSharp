using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PunishReport : IFlatbufferObject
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

	public string CondDescription1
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

	public string CondDescription2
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

	public string CondDescription3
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

	public string Cond1Key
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

	public string Cond2ey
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

	public string Cond3Key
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

	public string GetBoxKey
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PunishReport GetRootAsPunishReport(ByteBuffer _bb)
	{
		return GetRootAsPunishReport(_bb, default);
	}

	public static PunishReport GetRootAsPunishReport(ByteBuffer _bb, PunishReport obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PunishReport __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCondDescription1Bytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetCondDescription1Array()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCondDescription2Bytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetCondDescription2Array()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCondDescription3Bytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetCondDescription3Array()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCond1KeyBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetCond1KeyArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCond2eyBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetCond2eyArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCond3KeyBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetCond3KeyArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGetBoxKeyBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetGetBoxKeyArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}
}
