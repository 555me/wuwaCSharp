using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct QualityInfo : IFlatbufferObject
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

	public string TextColor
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

	public string DropColor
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

	public string TypeADropColor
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

	public string FrameIconColor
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

	public string BackgroundColor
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

	public string PhantomColor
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

	public string InteractionHintColor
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

	public string GachaQualityNiagara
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

	public string TipQualityTexture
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

	public string GachaQualityTexture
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

	public string GachaBgTexture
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

	public string BackgroundSprite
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

	public string VerticalGradientSprite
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

	public string TipsSprite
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

	public string SpecialEffects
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

	public string DissipateEffects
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

	public string NewItemGetEffects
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

	public string ConsumeFilterText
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

	public string PayShopTexture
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

	public string NewPayShopTexture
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

	public string PayShopQualitySprite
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

	public string PhantomSprite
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

	public string DropItemQualityNiagaraPath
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

	public string MediumItemGridQualitySpritePath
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

	public string TypeAGridQualitySpritePath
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

	public string QualityColor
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

	public string RouletteTipsQualityTexPath
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AcquireQualityTexPath
	{
		get
		{
			int num = __p.__offset(62);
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
			int num = __p.__offset(64);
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
			int num = __p.__offset(66);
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
			int num = __p.__offset(68);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string CalabashLevelUpViewShowText
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string UnlockVisionQuality
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string UnlockVisionQualityColor
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int TrainingWeight
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string RoleTrialQualityColor
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SkinQuality
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SkinQualityItemA
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SkinItemColor
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SkinItemBg
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RoleSkinQualityBg
	{
		get
		{
			int num = __p.__offset(88);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string WeaponSkinQualityBg
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ComposeQualityBg
	{
		get
		{
			int num = __p.__offset(92);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PayShopQualityTexture
	{
		get
		{
			int num = __p.__offset(94);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PayShopQualityLightTexture
	{
		get
		{
			int num = __p.__offset(96);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PayShopLineColor
	{
		get
		{
			int num = __p.__offset(98);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string VisionGridQualitySpritePath
	{
		get
		{
			int num = __p.__offset(100);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PayShopItemQualityTexture
	{
		get
		{
			int num = __p.__offset(102);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PayShopItemQualityLightTexture
	{
		get
		{
			int num = __p.__offset(104);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PayShopItemLineColor
	{
		get
		{
			int num = __p.__offset(106);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string VisionNameColor
	{
		get
		{
			int num = __p.__offset(108);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string VisionGetTipsBgPath
	{
		get
		{
			int num = __p.__offset(110);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ItemTipsEffectColor
	{
		get
		{
			int num = __p.__offset(112);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TypeAItemTipsEffectColor
	{
		get
		{
			int num = __p.__offset(114);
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
			int num = __p.__offset(116);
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
			int num = __p.__offset(118);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TextureVisionQuailtyFlow
	{
		get
		{
			int num = __p.__offset(120);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TextureVisionQuailtyBg
	{
		get
		{
			int num = __p.__offset(122);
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

	public static QualityInfo GetRootAsQualityInfo(ByteBuffer _bb)
	{
		return GetRootAsQualityInfo(_bb, default);
	}

	public static QualityInfo GetRootAsQualityInfo(ByteBuffer _bb, QualityInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public QualityInfo __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetTextColorBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTextColorArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDropColorBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetDropColorArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTypeADropColorBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTypeADropColorArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFrameIconColorBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetFrameIconColorArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBackgroundColorBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetBackgroundColorArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPhantomColorBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetPhantomColorArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetInteractionHintColorBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetInteractionHintColorArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGachaQualityNiagaraBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetGachaQualityNiagaraArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTipQualityTextureBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetTipQualityTextureArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGachaQualityTextureBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetGachaQualityTextureArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGachaBgTextureBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetGachaBgTextureArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBackgroundSpriteBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetBackgroundSpriteArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetVerticalGradientSpriteBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetVerticalGradientSpriteArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTipsSpriteBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetTipsSpriteArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpecialEffectsBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetSpecialEffectsArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDissipateEffectsBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetDissipateEffectsArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNewItemGetEffectsBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetNewItemGetEffectsArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetConsumeFilterTextBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetConsumeFilterTextArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPayShopTextureBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetPayShopTextureArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNewPayShopTextureBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetNewPayShopTextureArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPayShopQualitySpriteBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetPayShopQualitySpriteArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPhantomSpriteBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetPhantomSpriteArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDropItemQualityNiagaraPathBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetDropItemQualityNiagaraPathArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMediumItemGridQualitySpritePathBytes()
	{
		return __p.__vector_as_span<byte>(54, 1);
	}

	public byte[] GetMediumItemGridQualitySpritePathArray()
	{
		return __p.__vector_as_array<byte>(54) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTypeAGridQualitySpritePathBytes()
	{
		return __p.__vector_as_span<byte>(56, 1);
	}

	public byte[] GetTypeAGridQualitySpritePathArray()
	{
		return __p.__vector_as_array<byte>(56) ?? Array.Empty<byte>();
	}

	public Span<byte> GetQualityColorBytes()
	{
		return __p.__vector_as_span<byte>(58, 1);
	}

	public byte[] GetQualityColorArray()
	{
		return __p.__vector_as_array<byte>(58) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRouletteTipsQualityTexPathBytes()
	{
		return __p.__vector_as_span<byte>(60, 1);
	}

	public byte[] GetRouletteTipsQualityTexPathArray()
	{
		return __p.__vector_as_array<byte>(60) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAcquireQualityTexPathBytes()
	{
		return __p.__vector_as_span<byte>(62, 1);
	}

	public byte[] GetAcquireQualityTexPathArray()
	{
		return __p.__vector_as_array<byte>(62) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAcquireNewItemQualityTexPathBytes()
	{
		return __p.__vector_as_span<byte>(64, 1);
	}

	public byte[] GetAcquireNewItemQualityTexPathArray()
	{
		return __p.__vector_as_array<byte>(64) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAcquireQualitySpritePathBytes()
	{
		return __p.__vector_as_span<byte>(66, 1);
	}

	public byte[] GetAcquireQualitySpritePathArray()
	{
		return __p.__vector_as_array<byte>(66) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFilterIconPathBytes()
	{
		return __p.__vector_as_span<byte>(68, 1);
	}

	public byte[] GetFilterIconPathArray()
	{
		return __p.__vector_as_array<byte>(68) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCalabashLevelUpViewShowTextBytes()
	{
		return __p.__vector_as_span<byte>(70, 1);
	}

	public byte[] GetCalabashLevelUpViewShowTextArray()
	{
		return __p.__vector_as_array<byte>(70) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUnlockVisionQualityBytes()
	{
		return __p.__vector_as_span<byte>(72, 1);
	}

	public byte[] GetUnlockVisionQualityArray()
	{
		return __p.__vector_as_array<byte>(72) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUnlockVisionQualityColorBytes()
	{
		return __p.__vector_as_span<byte>(74, 1);
	}

	public byte[] GetUnlockVisionQualityColorArray()
	{
		return __p.__vector_as_array<byte>(74) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleTrialQualityColorBytes()
	{
		return __p.__vector_as_span<byte>(78, 1);
	}

	public byte[] GetRoleTrialQualityColorArray()
	{
		return __p.__vector_as_array<byte>(78) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkinQualityBytes()
	{
		return __p.__vector_as_span<byte>(80, 1);
	}

	public byte[] GetSkinQualityArray()
	{
		return __p.__vector_as_array<byte>(80) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkinQualityItemABytes()
	{
		return __p.__vector_as_span<byte>(82, 1);
	}

	public byte[] GetSkinQualityItemAArray()
	{
		return __p.__vector_as_array<byte>(82) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkinItemColorBytes()
	{
		return __p.__vector_as_span<byte>(84, 1);
	}

	public byte[] GetSkinItemColorArray()
	{
		return __p.__vector_as_array<byte>(84) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkinItemBgBytes()
	{
		return __p.__vector_as_span<byte>(86, 1);
	}

	public byte[] GetSkinItemBgArray()
	{
		return __p.__vector_as_array<byte>(86) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleSkinQualityBgBytes()
	{
		return __p.__vector_as_span<byte>(88, 1);
	}

	public byte[] GetRoleSkinQualityBgArray()
	{
		return __p.__vector_as_array<byte>(88) ?? Array.Empty<byte>();
	}

	public Span<byte> GetWeaponSkinQualityBgBytes()
	{
		return __p.__vector_as_span<byte>(90, 1);
	}

	public byte[] GetWeaponSkinQualityBgArray()
	{
		return __p.__vector_as_array<byte>(90) ?? Array.Empty<byte>();
	}

	public Span<byte> GetComposeQualityBgBytes()
	{
		return __p.__vector_as_span<byte>(92, 1);
	}

	public byte[] GetComposeQualityBgArray()
	{
		return __p.__vector_as_array<byte>(92) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPayShopQualityTextureBytes()
	{
		return __p.__vector_as_span<byte>(94, 1);
	}

	public byte[] GetPayShopQualityTextureArray()
	{
		return __p.__vector_as_array<byte>(94) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPayShopQualityLightTextureBytes()
	{
		return __p.__vector_as_span<byte>(96, 1);
	}

	public byte[] GetPayShopQualityLightTextureArray()
	{
		return __p.__vector_as_array<byte>(96) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPayShopLineColorBytes()
	{
		return __p.__vector_as_span<byte>(98, 1);
	}

	public byte[] GetPayShopLineColorArray()
	{
		return __p.__vector_as_array<byte>(98) ?? Array.Empty<byte>();
	}

	public Span<byte> GetVisionGridQualitySpritePathBytes()
	{
		return __p.__vector_as_span<byte>(100, 1);
	}

	public byte[] GetVisionGridQualitySpritePathArray()
	{
		return __p.__vector_as_array<byte>(100) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPayShopItemQualityTextureBytes()
	{
		return __p.__vector_as_span<byte>(102, 1);
	}

	public byte[] GetPayShopItemQualityTextureArray()
	{
		return __p.__vector_as_array<byte>(102) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPayShopItemQualityLightTextureBytes()
	{
		return __p.__vector_as_span<byte>(104, 1);
	}

	public byte[] GetPayShopItemQualityLightTextureArray()
	{
		return __p.__vector_as_array<byte>(104) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPayShopItemLineColorBytes()
	{
		return __p.__vector_as_span<byte>(106, 1);
	}

	public byte[] GetPayShopItemLineColorArray()
	{
		return __p.__vector_as_array<byte>(106) ?? Array.Empty<byte>();
	}

	public Span<byte> GetVisionNameColorBytes()
	{
		return __p.__vector_as_span<byte>(108, 1);
	}

	public byte[] GetVisionNameColorArray()
	{
		return __p.__vector_as_array<byte>(108) ?? Array.Empty<byte>();
	}

	public Span<byte> GetVisionGetTipsBgPathBytes()
	{
		return __p.__vector_as_span<byte>(110, 1);
	}

	public byte[] GetVisionGetTipsBgPathArray()
	{
		return __p.__vector_as_array<byte>(110) ?? Array.Empty<byte>();
	}

	public Span<byte> GetItemTipsEffectColorBytes()
	{
		return __p.__vector_as_span<byte>(112, 1);
	}

	public byte[] GetItemTipsEffectColorArray()
	{
		return __p.__vector_as_array<byte>(112) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTypeAItemTipsEffectColorBytes()
	{
		return __p.__vector_as_span<byte>(114, 1);
	}

	public byte[] GetTypeAItemTipsEffectColorArray()
	{
		return __p.__vector_as_array<byte>(114) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTextureAcquireFlowBytes()
	{
		return __p.__vector_as_span<byte>(116, 1);
	}

	public byte[] GetTextureAcquireFlowArray()
	{
		return __p.__vector_as_array<byte>(116) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTextureAcquireBgBytes()
	{
		return __p.__vector_as_span<byte>(118, 1);
	}

	public byte[] GetTextureAcquireBgArray()
	{
		return __p.__vector_as_array<byte>(118) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTextureVisionQuailtyFlowBytes()
	{
		return __p.__vector_as_span<byte>(120, 1);
	}

	public byte[] GetTextureVisionQuailtyFlowArray()
	{
		return __p.__vector_as_array<byte>(120) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTextureVisionQuailtyBgBytes()
	{
		return __p.__vector_as_span<byte>(122, 1);
	}

	public byte[] GetTextureVisionQuailtyBgArray()
	{
		return __p.__vector_as_array<byte>(122) ?? Array.Empty<byte>();
	}
}
