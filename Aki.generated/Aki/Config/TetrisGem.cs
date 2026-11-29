using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TetrisGem : IFlatbufferObject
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

	public string BgPath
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

	public string FramePath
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

	public string GemPath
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

	public string IconPath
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

	public string TargetIconPath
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

	public string TargetBgPath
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

	public string TargetTextureBgPath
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

	public string ColorValue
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

	public string NiaGlowColorValue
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

	public string NiaGlowSweepColorValue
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

	public string OneSealPath
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TwoSealPath
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BombBgPath
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BombLargeIconPath
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BombSmallIconPath
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SuperBombBgPath
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SuperBombLargeIconPath
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SuperBombSmallIconPath
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BombDecorationColorValue
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BombDecorationChargeColorValue
	{
		get
		{
			int num = __p.__offset(44);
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

	public static TetrisGem GetRootAsTetrisGem(ByteBuffer _bb)
	{
		return GetRootAsTetrisGem(_bb, default);
	}

	public static TetrisGem GetRootAsTetrisGem(ByteBuffer _bb, TetrisGem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TetrisGem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBgPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBgPathArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFramePathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetFramePathArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGemPathBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetGemPathArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconPathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetIconPathArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTargetIconPathBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetTargetIconPathArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTargetBgPathBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetTargetBgPathArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTargetTextureBgPathBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetTargetTextureBgPathArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetColorValueBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetColorValueArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNiaGlowColorValueBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetNiaGlowColorValueArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNiaGlowSweepColorValueBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetNiaGlowSweepColorValueArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetOneSealPathBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetOneSealPathArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTwoSealPathBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetTwoSealPathArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBombBgPathBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetBombBgPathArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBombLargeIconPathBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetBombLargeIconPathArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBombSmallIconPathBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetBombSmallIconPathArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSuperBombBgPathBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetSuperBombBgPathArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSuperBombLargeIconPathBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetSuperBombLargeIconPathArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSuperBombSmallIconPathBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetSuperBombSmallIconPathArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBombDecorationColorValueBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetBombDecorationColorValueArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBombDecorationChargeColorValueBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetBombDecorationChargeColorValueArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}
}
