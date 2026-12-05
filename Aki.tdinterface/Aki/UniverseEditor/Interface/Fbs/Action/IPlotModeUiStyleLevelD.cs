using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlotModeUiStyleLevelD : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlotModeUiStyleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlotModeUiStyleType.LevelD;
			}
			return (EPlotModeUiStyleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TUiStyleOfLevelD UiStyleType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TUiStyleOfLevelD.NONE;
			}
			return (TUiStyleOfLevelD)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlotModeUiStyleLevelD GetRootAsIPlotModeUiStyleLevelD(ByteBuffer _bb)
	{
		return GetRootAsIPlotModeUiStyleLevelD(_bb, default);
	}

	public static IPlotModeUiStyleLevelD GetRootAsIPlotModeUiStyleLevelD(ByteBuffer _bb, IPlotModeUiStyleLevelD obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlotModeUiStyleLevelD __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? UiStyle<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IUiStyleGiantSubtitleOfLevelD UiStyleAsIUiStyleGiantSubtitleOfLevelD()
	{
		return this.UiStyle<IUiStyleGiantSubtitleOfLevelD>().Value;
	}

	public IUiStylePlayPianoOfLevelD UiStyleAsIUiStylePlayPianoOfLevelD()
	{
		return this.UiStyle<IUiStylePlayPianoOfLevelD>().Value;
	}

	public static Offset<IPlotModeUiStyleLevelD> CreateIPlotModeUiStyleLevelD(FlatBufferBuilder builder, EPlotModeUiStyleType Type = EPlotModeUiStyleType.LevelD, TUiStyleOfLevelD UiStyle_type = TUiStyleOfLevelD.NONE, int UiStyleOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddUiStyle(builder, UiStyleOffset);
		AddUiStyleType(builder, UiStyle_type);
		AddType(builder, Type);
		return EndIPlotModeUiStyleLevelD(builder);
	}

	public static void StartIPlotModeUiStyleLevelD(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EPlotModeUiStyleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddUiStyleType(FlatBufferBuilder builder, TUiStyleOfLevelD uiStyleType)
	{
		builder.AddByte(1, (byte)uiStyleType, (byte)0);
	}

	public static void AddUiStyle(FlatBufferBuilder builder, int uiStyleOffset)
	{
		builder.AddOffset(2, uiStyleOffset, 0);
	}

	public static Offset<IPlotModeUiStyleLevelD> EndIPlotModeUiStyleLevelD(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlotModeUiStyleLevelD>(builder.EndTable());
	}

	public IPlotModeUiStyleLevelDT UnPack()
	{
		IPlotModeUiStyleLevelDT plotModeUiStyleLevelDT = new IPlotModeUiStyleLevelDT();
		UnPackTo(plotModeUiStyleLevelDT);
		return plotModeUiStyleLevelDT;
	}

	public void UnPackTo(IPlotModeUiStyleLevelDT _o)
	{
		_o.Type = Type;
		_o.UiStyle = new TUiStyleOfLevelDUnion();
		_o.UiStyle.Type = UiStyleType;
		switch (UiStyleType)
		{
		case TUiStyleOfLevelD.IUiStyleGiantSubtitleOfLevelD:
			_o.UiStyle.Value = (this.UiStyle<IUiStyleGiantSubtitleOfLevelD>().HasValue ? this.UiStyle<IUiStyleGiantSubtitleOfLevelD>().Value.UnPack() : null);
			break;
		case TUiStyleOfLevelD.IUiStylePlayPianoOfLevelD:
			_o.UiStyle.Value = (this.UiStyle<IUiStylePlayPianoOfLevelD>().HasValue ? this.UiStyle<IUiStylePlayPianoOfLevelD>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IPlotModeUiStyleLevelD> Pack(FlatBufferBuilder builder, IPlotModeUiStyleLevelDT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TUiStyleOfLevelD uiStyle_type = ((_o.UiStyle != null) ? _o.UiStyle.Type : TUiStyleOfLevelD.NONE);
		int uiStyleOffset = ((_o.UiStyle != null) ? TUiStyleOfLevelDUnion.Pack(builder, _o.UiStyle) : 0);
		return CreateIPlotModeUiStyleLevelD(builder, _o.Type, uiStyle_type, uiStyleOffset);
	}
}
