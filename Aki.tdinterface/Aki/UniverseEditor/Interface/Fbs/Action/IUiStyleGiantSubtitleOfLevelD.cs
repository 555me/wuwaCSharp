using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUiStyleGiantSubtitleOfLevelD : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EUiStyleTypeOfLevelD Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EUiStyleTypeOfLevelD.GiantSubtitle;
			}
			return (EUiStyleTypeOfLevelD)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EGiantSubtitleStyle Style
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EGiantSubtitleStyle.Neutral;
			}
			return (EGiantSubtitleStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUiStyleGiantSubtitleOfLevelD GetRootAsIUiStyleGiantSubtitleOfLevelD(ByteBuffer _bb)
	{
		return GetRootAsIUiStyleGiantSubtitleOfLevelD(_bb, default);
	}

	public static IUiStyleGiantSubtitleOfLevelD GetRootAsIUiStyleGiantSubtitleOfLevelD(ByteBuffer _bb, IUiStyleGiantSubtitleOfLevelD obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUiStyleGiantSubtitleOfLevelD __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUiStyleGiantSubtitleOfLevelD> CreateIUiStyleGiantSubtitleOfLevelD(FlatBufferBuilder builder, EUiStyleTypeOfLevelD Type = EUiStyleTypeOfLevelD.GiantSubtitle, EGiantSubtitleStyle Style = EGiantSubtitleStyle.Neutral)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddStyle(builder, Style);
		AddType(builder, Type);
		return EndIUiStyleGiantSubtitleOfLevelD(builder);
	}

	public static void StartIUiStyleGiantSubtitleOfLevelD(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EUiStyleTypeOfLevelD type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStyle(FlatBufferBuilder builder, EGiantSubtitleStyle style)
	{
		builder.AddByte(1, (byte)style, (byte)0);
	}

	public static Offset<IUiStyleGiantSubtitleOfLevelD> EndIUiStyleGiantSubtitleOfLevelD(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUiStyleGiantSubtitleOfLevelD>(builder.EndTable());
	}

	public IUiStyleGiantSubtitleOfLevelDT UnPack()
	{
		IUiStyleGiantSubtitleOfLevelDT uiStyleGiantSubtitleOfLevelDT = new IUiStyleGiantSubtitleOfLevelDT();
		UnPackTo(uiStyleGiantSubtitleOfLevelDT);
		return uiStyleGiantSubtitleOfLevelDT;
	}

	public void UnPackTo(IUiStyleGiantSubtitleOfLevelDT _o)
	{
		_o.Type = Type;
		_o.Style = Style;
	}

	public static Offset<IUiStyleGiantSubtitleOfLevelD> Pack(FlatBufferBuilder builder, IUiStyleGiantSubtitleOfLevelDT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIUiStyleGiantSubtitleOfLevelD(builder, _o.Type, _o.Style);
	}
}
