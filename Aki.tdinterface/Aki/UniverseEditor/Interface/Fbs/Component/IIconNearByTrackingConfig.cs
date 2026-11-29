using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IIconNearByTrackingConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ShowRange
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

	public int HideRange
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

	public ENearbyTrackingTexture TexturePath
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ENearbyTrackingTexture.BigTeleporter;
			}
			return (ENearbyTrackingTexture)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? UiOffset
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Duration
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IIconNearByTrackingConfig GetRootAsIIconNearByTrackingConfig(ByteBuffer _bb)
	{
		return GetRootAsIIconNearByTrackingConfig(_bb, default);
	}

	public static IIconNearByTrackingConfig GetRootAsIIconNearByTrackingConfig(ByteBuffer _bb, IIconNearByTrackingConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IIconNearByTrackingConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IIconNearByTrackingConfig> CreateIIconNearByTrackingConfig(FlatBufferBuilder builder, int ShowRange = 0, int HideRange = 0, ENearbyTrackingTexture TexturePath = ENearbyTrackingTexture.BigTeleporter, Offset<IVectorInfo> UiOffsetOffset = default(Offset<IVectorInfo>), float Duration = 0f, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddDuration(builder, Duration);
		AddUiOffset(builder, UiOffsetOffset);
		AddHideRange(builder, HideRange);
		AddShowRange(builder, ShowRange);
		AddNullMask(builder, NullMask);
		AddTexturePath(builder, TexturePath);
		return EndIIconNearByTrackingConfig(builder);
	}

	public static void StartIIconNearByTrackingConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddShowRange(FlatBufferBuilder builder, int showRange)
	{
		builder.AddInt(0, showRange, 0);
	}

	public static void AddHideRange(FlatBufferBuilder builder, int hideRange)
	{
		builder.AddInt(1, hideRange, 0);
	}

	public static void AddTexturePath(FlatBufferBuilder builder, ENearbyTrackingTexture texturePath)
	{
		builder.AddByte(2, (byte)texturePath, (byte)0);
	}

	public static void AddUiOffset(FlatBufferBuilder builder, Offset<IVectorInfo> uiOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, uiOffsetOffset.Value, 0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(4, duration, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IIconNearByTrackingConfig> EndIIconNearByTrackingConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IIconNearByTrackingConfig>(builder.EndTable());
	}

	public IIconNearByTrackingConfigT UnPack()
	{
		IIconNearByTrackingConfigT iconNearByTrackingConfigT = new IIconNearByTrackingConfigT();
		UnPackTo(iconNearByTrackingConfigT);
		return iconNearByTrackingConfigT;
	}

	public void UnPackTo(IIconNearByTrackingConfigT _o)
	{
		_o.ShowRange = ShowRange;
		_o.HideRange = HideRange;
		_o.TexturePath = TexturePath;
		_o.UiOffset = (UiOffset.HasValue ? UiOffset.Value.UnPack() : null);
		_o.Duration = Duration;
		_o.NullMask = NullMask;
	}

	public static Offset<IIconNearByTrackingConfig> Pack(FlatBufferBuilder builder, IIconNearByTrackingConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> uiOffsetOffset = ((_o.UiOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.UiOffset));
		return CreateIIconNearByTrackingConfig(builder, _o.ShowRange, _o.HideRange, _o.TexturePath, uiOffsetOffset, _o.Duration, _o.NullMask);
	}
}
