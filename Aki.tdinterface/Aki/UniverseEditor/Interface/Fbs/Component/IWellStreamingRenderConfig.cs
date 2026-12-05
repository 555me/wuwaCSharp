using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWellStreamingRenderConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IWellStreamingRenderSelfConfig? SelfConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IWellStreamingRenderSelfConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IWellStreamingRenderPointConfig? AsStreamPointConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IWellStreamingRenderPointConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWellStreamingRenderConfig GetRootAsIWellStreamingRenderConfig(ByteBuffer _bb)
	{
		return GetRootAsIWellStreamingRenderConfig(_bb, default);
	}

	public static IWellStreamingRenderConfig GetRootAsIWellStreamingRenderConfig(ByteBuffer _bb, IWellStreamingRenderConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWellStreamingRenderConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWellStreamingRenderConfig> CreateIWellStreamingRenderConfig(FlatBufferBuilder builder, Offset<IWellStreamingRenderSelfConfig> SelfConfigOffset = default(Offset<IWellStreamingRenderSelfConfig>), Offset<IWellStreamingRenderPointConfig> AsStreamPointConfigOffset = default(Offset<IWellStreamingRenderPointConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAsStreamPointConfig(builder, AsStreamPointConfigOffset);
		AddSelfConfig(builder, SelfConfigOffset);
		return EndIWellStreamingRenderConfig(builder);
	}

	public static void StartIWellStreamingRenderConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddSelfConfig(FlatBufferBuilder builder, Offset<IWellStreamingRenderSelfConfig> selfConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, selfConfigOffset.Value, 0);
	}

	public static void AddAsStreamPointConfig(FlatBufferBuilder builder, Offset<IWellStreamingRenderPointConfig> asStreamPointConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, asStreamPointConfigOffset.Value, 0);
	}

	public static Offset<IWellStreamingRenderConfig> EndIWellStreamingRenderConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWellStreamingRenderConfig>(builder.EndTable());
	}

	public IWellStreamingRenderConfigT UnPack()
	{
		IWellStreamingRenderConfigT wellStreamingRenderConfigT = new IWellStreamingRenderConfigT();
		UnPackTo(wellStreamingRenderConfigT);
		return wellStreamingRenderConfigT;
	}

	public void UnPackTo(IWellStreamingRenderConfigT _o)
	{
		_o.SelfConfig = (SelfConfig.HasValue ? SelfConfig.Value.UnPack() : null);
		_o.AsStreamPointConfig = (AsStreamPointConfig.HasValue ? AsStreamPointConfig.Value.UnPack() : null);
	}

	public static Offset<IWellStreamingRenderConfig> Pack(FlatBufferBuilder builder, IWellStreamingRenderConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IWellStreamingRenderSelfConfig> selfConfigOffset = ((_o.SelfConfig == null) ? default(Offset<IWellStreamingRenderSelfConfig>) : IWellStreamingRenderSelfConfig.Pack(builder, _o.SelfConfig));
		Offset<IWellStreamingRenderPointConfig> asStreamPointConfigOffset = ((_o.AsStreamPointConfig == null) ? default(Offset<IWellStreamingRenderPointConfig>) : IWellStreamingRenderPointConfig.Pack(builder, _o.AsStreamPointConfig));
		return CreateIWellStreamingRenderConfig(builder, selfConfigOffset, asStreamPointConfigOffset);
	}
}
