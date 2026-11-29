using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ElementInfo : IFlatbufferObject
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

	public string Describe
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

	public string Name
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

	public string Icon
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

	public string Icon2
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

	public string Icon3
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

	public string Icon4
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

	public string Icon4Pure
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

	public string Icon5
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

	public string Icon6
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

	public string Icon7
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

	public string ElementChangeTexture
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

	public string ElementChangeColor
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

	public string ElementEffectColor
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

	public string ElementColor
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

	public string SkillTreeEffectColor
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

	public string SkillTreeIconColor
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

	public string SkillTreeLineColor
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

	public string Effect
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

	public string EffectTexturePath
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

	public string GachaElementBgSpritePath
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

	public string GachaSpritePath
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

	public string UltimateSkillColor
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

	public string SkillEffectColor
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

	public string SkillButtonEffectPath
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

	public string ElementBallEffectPath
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

	public string SpriteIcon1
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

	public string AudioEvent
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

	public string ItemTexture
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

	public string ElementChangeLineColor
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

	public string ElementChangeMainLineColor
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

	public string ElementChangeIconBgColor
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ElementInfo GetRootAsElementInfo(ByteBuffer _bb)
	{
		return GetRootAsElementInfo(_bb, default);
	}

	public static ElementInfo GetRootAsElementInfo(ByteBuffer _bb, ElementInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ElementInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDescribeBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDescribeArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIcon2Bytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetIcon2Array()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIcon3Bytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetIcon3Array()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIcon4Bytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetIcon4Array()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIcon4PureBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetIcon4PureArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIcon5Bytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetIcon5Array()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIcon6Bytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetIcon6Array()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIcon7Bytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetIcon7Array()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetElementChangeTextureBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetElementChangeTextureArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetElementChangeColorBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetElementChangeColorArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetElementEffectColorBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetElementEffectColorArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetElementColorBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetElementColorArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillTreeEffectColorBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetSkillTreeEffectColorArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillTreeIconColorBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetSkillTreeIconColorArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillTreeLineColorBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetSkillTreeLineColorArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEffectBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetEffectArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEffectTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetEffectTexturePathArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGachaElementBgSpritePathBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetGachaElementBgSpritePathArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGachaSpritePathBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetGachaSpritePathArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUltimateSkillColorBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetUltimateSkillColorArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillEffectColorBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetSkillEffectColorArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillButtonEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetSkillButtonEffectPathArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public Span<byte> GetElementBallEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(54, 1);
	}

	public byte[] GetElementBallEffectPathArray()
	{
		return __p.__vector_as_array<byte>(54) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpriteIcon1Bytes()
	{
		return __p.__vector_as_span<byte>(56, 1);
	}

	public byte[] GetSpriteIcon1Array()
	{
		return __p.__vector_as_array<byte>(56) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAudioEventBytes()
	{
		return __p.__vector_as_span<byte>(58, 1);
	}

	public byte[] GetAudioEventArray()
	{
		return __p.__vector_as_array<byte>(58) ?? Array.Empty<byte>();
	}

	public Span<byte> GetItemTextureBytes()
	{
		return __p.__vector_as_span<byte>(60, 1);
	}

	public byte[] GetItemTextureArray()
	{
		return __p.__vector_as_array<byte>(60) ?? Array.Empty<byte>();
	}

	public Span<byte> GetElementChangeLineColorBytes()
	{
		return __p.__vector_as_span<byte>(62, 1);
	}

	public byte[] GetElementChangeLineColorArray()
	{
		return __p.__vector_as_array<byte>(62) ?? Array.Empty<byte>();
	}

	public Span<byte> GetElementChangeMainLineColorBytes()
	{
		return __p.__vector_as_span<byte>(64, 1);
	}

	public byte[] GetElementChangeMainLineColorArray()
	{
		return __p.__vector_as_array<byte>(64) ?? Array.Empty<byte>();
	}

	public Span<byte> GetElementChangeIconBgColorBytes()
	{
		return __p.__vector_as_span<byte>(66, 1);
	}

	public byte[] GetElementChangeIconBgColorArray()
	{
		return __p.__vector_as_array<byte>(66) ?? Array.Empty<byte>();
	}
}
