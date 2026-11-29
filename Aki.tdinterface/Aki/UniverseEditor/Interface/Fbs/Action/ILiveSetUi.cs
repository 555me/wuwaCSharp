using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveSetUi : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TLiveUiConfig UiConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TLiveUiConfig.NONE;
			}
			return (TLiveUiConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILiveSetUi GetRootAsILiveSetUi(ByteBuffer _bb)
	{
		return GetRootAsILiveSetUi(_bb, default);
	}

	public static ILiveSetUi GetRootAsILiveSetUi(ByteBuffer _bb, ILiveSetUi obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveSetUi __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? UiConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ILiveUiFinishConfig UiConfigAsILiveUiFinishConfig()
	{
		return this.UiConfig<ILiveUiFinishConfig>().Value;
	}

	public ILiveUiHideConfig UiConfigAsILiveUiHideConfig()
	{
		return this.UiConfig<ILiveUiHideConfig>().Value;
	}

	public ILiveUiPauseConfig UiConfigAsILiveUiPauseConfig()
	{
		return this.UiConfig<ILiveUiPauseConfig>().Value;
	}

	public ILiveUiResumeConfig UiConfigAsILiveUiResumeConfig()
	{
		return this.UiConfig<ILiveUiResumeConfig>().Value;
	}

	public ILiveUiShowConfig UiConfigAsILiveUiShowConfig()
	{
		return this.UiConfig<ILiveUiShowConfig>().Value;
	}

	public ILiveUiStartConfig UiConfigAsILiveUiStartConfig()
	{
		return this.UiConfig<ILiveUiStartConfig>().Value;
	}

	public static Offset<ILiveSetUi> CreateILiveSetUi(FlatBufferBuilder builder, TLiveUiConfig UiConfig_type = TLiveUiConfig.NONE, int UiConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddUiConfig(builder, UiConfigOffset);
		AddUiConfigType(builder, UiConfig_type);
		return EndILiveSetUi(builder);
	}

	public static void StartILiveSetUi(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddUiConfigType(FlatBufferBuilder builder, TLiveUiConfig uiConfigType)
	{
		builder.AddByte(0, (byte)uiConfigType, (byte)0);
	}

	public static void AddUiConfig(FlatBufferBuilder builder, int uiConfigOffset)
	{
		builder.AddOffset(1, uiConfigOffset, 0);
	}

	public static Offset<ILiveSetUi> EndILiveSetUi(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveSetUi>(builder.EndTable());
	}

	public ILiveSetUiT UnPack()
	{
		ILiveSetUiT liveSetUiT = new ILiveSetUiT();
		UnPackTo(liveSetUiT);
		return liveSetUiT;
	}

	public void UnPackTo(ILiveSetUiT _o)
	{
		_o.UiConfig = new TLiveUiConfigUnion();
		_o.UiConfig.Type = UiConfigType;
		switch (UiConfigType)
		{
		case TLiveUiConfig.ILiveUiFinishConfig:
			_o.UiConfig.Value = (this.UiConfig<ILiveUiFinishConfig>().HasValue ? this.UiConfig<ILiveUiFinishConfig>().Value.UnPack() : null);
			break;
		case TLiveUiConfig.ILiveUiHideConfig:
			_o.UiConfig.Value = (this.UiConfig<ILiveUiHideConfig>().HasValue ? this.UiConfig<ILiveUiHideConfig>().Value.UnPack() : null);
			break;
		case TLiveUiConfig.ILiveUiPauseConfig:
			_o.UiConfig.Value = (this.UiConfig<ILiveUiPauseConfig>().HasValue ? this.UiConfig<ILiveUiPauseConfig>().Value.UnPack() : null);
			break;
		case TLiveUiConfig.ILiveUiResumeConfig:
			_o.UiConfig.Value = (this.UiConfig<ILiveUiResumeConfig>().HasValue ? this.UiConfig<ILiveUiResumeConfig>().Value.UnPack() : null);
			break;
		case TLiveUiConfig.ILiveUiShowConfig:
			_o.UiConfig.Value = (this.UiConfig<ILiveUiShowConfig>().HasValue ? this.UiConfig<ILiveUiShowConfig>().Value.UnPack() : null);
			break;
		case TLiveUiConfig.ILiveUiStartConfig:
			_o.UiConfig.Value = (this.UiConfig<ILiveUiStartConfig>().HasValue ? this.UiConfig<ILiveUiStartConfig>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ILiveSetUi> Pack(FlatBufferBuilder builder, ILiveSetUiT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TLiveUiConfig uiConfig_type = ((_o.UiConfig != null) ? _o.UiConfig.Type : TLiveUiConfig.NONE);
		int uiConfigOffset = ((_o.UiConfig != null) ? TLiveUiConfigUnion.Pack(builder, _o.UiConfig) : 0);
		return CreateILiveSetUi(builder, uiConfig_type, uiConfigOffset);
	}
}
