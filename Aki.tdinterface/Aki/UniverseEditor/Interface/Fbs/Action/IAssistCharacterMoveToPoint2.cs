using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAssistCharacterMoveToPoint2 : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TAssistCharacterMoveToPointOption OptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TAssistCharacterMoveToPointOption.NONE;
			}
			return (TAssistCharacterMoveToPointOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAssistCharacterMoveToPoint2 GetRootAsIAssistCharacterMoveToPoint2(ByteBuffer _bb)
	{
		return GetRootAsIAssistCharacterMoveToPoint2(_bb, default);
	}

	public static IAssistCharacterMoveToPoint2 GetRootAsIAssistCharacterMoveToPoint2(ByteBuffer _bb, IAssistCharacterMoveToPoint2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAssistCharacterMoveToPoint2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Option<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAssistCharacterEnterMoveToPoint OptionAsIAssistCharacterEnterMoveToPoint()
	{
		return this.Option<IAssistCharacterEnterMoveToPoint>().Value;
	}

	public IAssistCharacterExitMoveToPoint OptionAsIAssistCharacterExitMoveToPoint()
	{
		return this.Option<IAssistCharacterExitMoveToPoint>().Value;
	}

	public static Offset<IAssistCharacterMoveToPoint2> CreateIAssistCharacterMoveToPoint2(FlatBufferBuilder builder, TAssistCharacterMoveToPointOption Option_type = TAssistCharacterMoveToPointOption.NONE, int OptionOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOption(builder, OptionOffset);
		AddOptionType(builder, Option_type);
		return EndIAssistCharacterMoveToPoint2(builder);
	}

	public static void StartIAssistCharacterMoveToPoint2(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddOptionType(FlatBufferBuilder builder, TAssistCharacterMoveToPointOption optionType)
	{
		builder.AddByte(0, (byte)optionType, (byte)0);
	}

	public static void AddOption(FlatBufferBuilder builder, int optionOffset)
	{
		builder.AddOffset(1, optionOffset, 0);
	}

	public static Offset<IAssistCharacterMoveToPoint2> EndIAssistCharacterMoveToPoint2(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAssistCharacterMoveToPoint2>(builder.EndTable());
	}

	public IAssistCharacterMoveToPoint2T UnPack()
	{
		IAssistCharacterMoveToPoint2T assistCharacterMoveToPoint2T = new IAssistCharacterMoveToPoint2T();
		UnPackTo(assistCharacterMoveToPoint2T);
		return assistCharacterMoveToPoint2T;
	}

	public void UnPackTo(IAssistCharacterMoveToPoint2T _o)
	{
		_o.Option = new TAssistCharacterMoveToPointOptionUnion();
		_o.Option.Type = OptionType;
		switch (OptionType)
		{
		case TAssistCharacterMoveToPointOption.IAssistCharacterEnterMoveToPoint:
			_o.Option.Value = (this.Option<IAssistCharacterEnterMoveToPoint>().HasValue ? this.Option<IAssistCharacterEnterMoveToPoint>().Value.UnPack() : null);
			break;
		case TAssistCharacterMoveToPointOption.IAssistCharacterExitMoveToPoint:
			_o.Option.Value = (this.Option<IAssistCharacterExitMoveToPoint>().HasValue ? this.Option<IAssistCharacterExitMoveToPoint>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IAssistCharacterMoveToPoint2> Pack(FlatBufferBuilder builder, IAssistCharacterMoveToPoint2T _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TAssistCharacterMoveToPointOption option_type = ((_o.Option != null) ? _o.Option.Type : TAssistCharacterMoveToPointOption.NONE);
		int optionOffset = ((_o.Option != null) ? TAssistCharacterMoveToPointOptionUnion.Pack(builder, _o.Option) : 0);
		return CreateIAssistCharacterMoveToPoint2(builder, option_type, optionOffset);
	}
}
