using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct ITwoDimensionBgConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string BgUrl
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Width
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Height
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float Scale
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITwoDimensionBgConfig GetRootAsITwoDimensionBgConfig(ByteBuffer _bb)
	{
		return GetRootAsITwoDimensionBgConfig(_bb, default);
	}

	public static ITwoDimensionBgConfig GetRootAsITwoDimensionBgConfig(ByteBuffer _bb, ITwoDimensionBgConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITwoDimensionBgConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBgUrlBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetBgUrlArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ITwoDimensionBgConfig> CreateITwoDimensionBgConfig(FlatBufferBuilder builder, StringOffset BgUrlOffset = default(StringOffset), int Width = 0, int Height = 0, float Scale = 0f)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddScale(builder, Scale);
		AddHeight(builder, Height);
		AddWidth(builder, Width);
		AddBgUrl(builder, BgUrlOffset);
		return EndITwoDimensionBgConfig(builder);
	}

	public static void StartITwoDimensionBgConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddBgUrl(FlatBufferBuilder builder, StringOffset bgUrlOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, bgUrlOffset.Value, 0);
	}

	public static void AddWidth(FlatBufferBuilder builder, int width)
	{
		builder.AddInt(1, width, 0);
	}

	public static void AddHeight(FlatBufferBuilder builder, int height)
	{
		builder.AddInt(2, height, 0);
	}

	public static void AddScale(FlatBufferBuilder builder, float scale)
	{
		builder.AddFloat(3, scale, 0.0);
	}

	public static Offset<ITwoDimensionBgConfig> EndITwoDimensionBgConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITwoDimensionBgConfig>(builder.EndTable());
	}

	public ITwoDimensionBgConfigT UnPack()
	{
		ITwoDimensionBgConfigT twoDimensionBgConfigT = new ITwoDimensionBgConfigT();
		UnPackTo(twoDimensionBgConfigT);
		return twoDimensionBgConfigT;
	}

	public void UnPackTo(ITwoDimensionBgConfigT _o)
	{
		_o.BgUrl = BgUrl;
		_o.Width = Width;
		_o.Height = Height;
		_o.Scale = Scale;
	}

	public static Offset<ITwoDimensionBgConfig> Pack(FlatBufferBuilder builder, ITwoDimensionBgConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset bgUrlOffset = ((_o.BgUrl == null) ? default(StringOffset) : builder.CreateString(_o.BgUrl));
		return CreateITwoDimensionBgConfig(builder, bgUrlOffset, _o.Width, _o.Height, _o.Scale);
	}
}
