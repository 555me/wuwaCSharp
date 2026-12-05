using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AbyssQuality : IFlatbufferObject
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

	public string Bg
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

	public string AbyssItemBg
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

	public string AbyssCoreItemBg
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

	public string AbyssCoreItemFormationBg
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

	public string AbyssItemFormationBg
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

	public string AbyssItemFormationBgColor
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

	public string InteractionHintColor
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

	public string Mesh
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

	public string PayShopQualitySprite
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

	public string AbyssPassiveItemBg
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

	public string AbyssSpecialEffects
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

	public string AbyssTailEffects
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

	public string AbyssDissipateEffects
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

	public string MediumItemGridQualitySpritePath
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

	public string QualityColor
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

	public string DropColor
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

	public string TipsQualityTexturePath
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

	public int RecoveryRewardItem
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string AcquireQualityTexPath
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

	public string TextColor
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

	public string AcquireNewItemQualityTexPath
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AcquireQualitySpritePath
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Name
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BackgroundSprite
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FilterIconPath
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TextureAcquireFlow
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TextureAcquireBg
	{
		get
		{
			int num = __p.__offset(58);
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

	public static AbyssQuality GetRootAsAbyssQuality(ByteBuffer _bb)
	{
		return GetRootAsAbyssQuality(_bb, default);
	}

	public static AbyssQuality GetRootAsAbyssQuality(ByteBuffer _bb, AbyssQuality obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AbyssQuality __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBgBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBgArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAbyssItemBgBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetAbyssItemBgArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAbyssCoreItemBgBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetAbyssCoreItemBgArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAbyssCoreItemFormationBgBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetAbyssCoreItemFormationBgArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAbyssItemFormationBgBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetAbyssItemFormationBgArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAbyssItemFormationBgColorBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetAbyssItemFormationBgColorArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetInteractionHintColorBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetInteractionHintColorArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMeshBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetMeshArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPayShopQualitySpriteBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetPayShopQualitySpriteArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAbyssPassiveItemBgBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetAbyssPassiveItemBgArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAbyssSpecialEffectsBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetAbyssSpecialEffectsArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAbyssTailEffectsBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetAbyssTailEffectsArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAbyssDissipateEffectsBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetAbyssDissipateEffectsArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMediumItemGridQualitySpritePathBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetMediumItemGridQualitySpritePathArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetQualityColorBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetQualityColorArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDropColorBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetDropColorArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTipsQualityTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetTipsQualityTexturePathArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAcquireQualityTexPathBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetAcquireQualityTexPathArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTextColorBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetTextColorArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAcquireNewItemQualityTexPathBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetAcquireNewItemQualityTexPathArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAcquireQualitySpritePathBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetAcquireQualitySpritePathArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBackgroundSpriteBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetBackgroundSpriteArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFilterIconPathBytes()
	{
		return __p.__vector_as_span<byte>(54, 1);
	}

	public byte[] GetFilterIconPathArray()
	{
		return __p.__vector_as_array<byte>(54) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTextureAcquireFlowBytes()
	{
		return __p.__vector_as_span<byte>(56, 1);
	}

	public byte[] GetTextureAcquireFlowArray()
	{
		return __p.__vector_as_array<byte>(56) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTextureAcquireBgBytes()
	{
		return __p.__vector_as_span<byte>(58, 1);
	}

	public byte[] GetTextureAcquireBgArray()
	{
		return __p.__vector_as_array<byte>(58) ?? Array.Empty<byte>();
	}
}
