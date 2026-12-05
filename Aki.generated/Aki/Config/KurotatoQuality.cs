using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct KurotatoQuality : IFlatbufferObject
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

	public string CardQualityTexture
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

	public string InfoQualityTexture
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

	public string MediumItemGridQualitySpritePath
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

	public int SmallItemGridQualityId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string QualityName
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

	public string QualityColor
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

	public string QualityBoxColor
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

	public string AttrSelectQualityBg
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

	public string AttrSelectCircleLight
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

	public string AttrSelectCircle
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

	public string AttrSelectFrame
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

	public string AttrSelectLineTexture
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

	public string ItemGridNiagaraColor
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static KurotatoQuality GetRootAsKurotatoQuality(ByteBuffer _bb)
	{
		return GetRootAsKurotatoQuality(_bb, default);
	}

	public static KurotatoQuality GetRootAsKurotatoQuality(ByteBuffer _bb, KurotatoQuality obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public KurotatoQuality __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCardQualityTextureBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetCardQualityTextureArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetInfoQualityTextureBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetInfoQualityTextureArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMediumItemGridQualitySpritePathBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetMediumItemGridQualitySpritePathArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetQualityNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetQualityNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetQualityColorBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetQualityColorArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetQualityBoxColorBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetQualityBoxColorArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttrSelectQualityBgBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetAttrSelectQualityBgArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttrSelectCircleLightBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetAttrSelectCircleLightArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttrSelectCircleBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetAttrSelectCircleArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttrSelectFrameBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetAttrSelectFrameArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttrSelectLineTextureBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetAttrSelectLineTextureArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetItemGridNiagaraColorBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetItemGridNiagaraColorArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}
}
