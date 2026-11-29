using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FloroRanchRarity : IFlatbufferObject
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

	public string Color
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

	public string DetailCardBigBg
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

	public string DetailCardSmallBg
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

	public string SmallCardBg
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

	public string ShopCardBg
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

	public string SelectTexture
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

	public static FloroRanchRarity GetRootAsFloroRanchRarity(ByteBuffer _bb)
	{
		return GetRootAsFloroRanchRarity(_bb, default);
	}

	public static FloroRanchRarity GetRootAsFloroRanchRarity(ByteBuffer _bb, FloroRanchRarity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FloroRanchRarity __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetColorBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetColorArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDetailCardBigBgBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetDetailCardBigBgArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDetailCardSmallBgBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetDetailCardSmallBgArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSmallCardBgBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetSmallCardBgArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetShopCardBgBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetShopCardBgArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSelectTextureBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetSelectTextureArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}
}
