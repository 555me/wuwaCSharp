using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AnimalStandbyMontage : IFlatbufferObject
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

	public string Bp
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

	public string ClassName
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

	public string Tag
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

	public string MontageStart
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

	public string MontageLoop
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

	public string MontageEnd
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

	public string MontageBranch1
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

	public string MontageBranch2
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

	public string MontageBranch3
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string MontageBranch4
	{
		get
		{
			int num = __p.__offset(24);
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

	public static AnimalStandbyMontage GetRootAsAnimalStandbyMontage(ByteBuffer _bb)
	{
		return GetRootAsAnimalStandbyMontage(_bb, default);
	}

	public static AnimalStandbyMontage GetRootAsAnimalStandbyMontage(ByteBuffer _bb, AnimalStandbyMontage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AnimalStandbyMontage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBpBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBpArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetClassNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetClassNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTagBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTagArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageStartBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetMontageStartArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageLoopBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetMontageLoopArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageEndBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetMontageEndArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageBranch1Bytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetMontageBranch1Array()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageBranch2Bytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetMontageBranch2Array()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageBranch3Bytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetMontageBranch3Array()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageBranch4Bytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetMontageBranch4Array()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}
}
