using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RhythmBg : IFlatbufferObject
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

	public string BgItemColor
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

	public string BgMaskItemColor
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

	public string StartLevelSequence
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

	public string GlowItemTexture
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

	public string GlowItemMaterial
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

	public string NiaSphereParWhiteColor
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RhythmBg GetRootAsRhythmBg(ByteBuffer _bb)
	{
		return GetRootAsRhythmBg(_bb, default);
	}

	public static RhythmBg GetRootAsRhythmBg(ByteBuffer _bb, RhythmBg obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RhythmBg __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBgItemColorBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBgItemColorArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgMaskItemColorBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetBgMaskItemColorArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetStartLevelSequenceBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetStartLevelSequenceArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGlowItemTextureBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetGlowItemTextureArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGlowItemMaterialBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetGlowItemMaterialArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNiaSphereParWhiteColorBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetNiaSphereParWhiteColorArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}
}
