using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhotoFrame : IFlatbufferObject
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

	public string Icon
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

	public int RelativeItem
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SortId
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

	public int Mode
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool ShowDecoration
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float MaskWidth
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaskHeight
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float RhombusRadius
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float CircleMaskRadius
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float CircleMaskSoftness
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string MaskColor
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

	public float BackgroundStrength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0.5f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float RotationAngle
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float PreviewBlurIntensity
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 2f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float CaptureBlurIntensity
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 3f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float CircleRadius
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0.03f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float FrameThickness
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0.003f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float LineThickness
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0.0005f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ScreenRatio
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float AspectRatio
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float LengthRatio
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float WidthRatio
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ShadowPower
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 0.7f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ShadowRange
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 0.03f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ShadowStrength
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0.03f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string ShadowColor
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

	public float EmissionPower
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return 0.7f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float EmissionRange
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0.03f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float EmissionStrength
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0.03f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string EmissionColor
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

	public float PositionHorizon
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float PositionVertical
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string TexturePath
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PhotoFrame GetRootAsPhotoFrame(ByteBuffer _bb)
	{
		return GetRootAsPhotoFrame(_bb, default);
	}

	public static PhotoFrame GetRootAsPhotoFrame(ByteBuffer _bb, PhotoFrame obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhotoFrame __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetIconArray()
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

	public Span<byte> GetMaskColorBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetMaskColorArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetShadowColorBytes()
	{
		return __p.__vector_as_span<byte>(58, 1);
	}

	public byte[] GetShadowColorArray()
	{
		return __p.__vector_as_array<byte>(58) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEmissionColorBytes()
	{
		return __p.__vector_as_span<byte>(66, 1);
	}

	public byte[] GetEmissionColorArray()
	{
		return __p.__vector_as_array<byte>(66) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(72, 1);
	}

	public byte[] GetTexturePathArray()
	{
		return __p.__vector_as_array<byte>(72) ?? Array.Empty<byte>();
	}
}
