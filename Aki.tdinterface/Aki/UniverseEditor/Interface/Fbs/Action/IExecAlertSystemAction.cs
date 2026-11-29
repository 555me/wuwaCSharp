using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExecAlertSystemAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TAlertSystemOption OptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TAlertSystemOption.NONE;
			}
			return (TAlertSystemOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExecAlertSystemAction GetRootAsIExecAlertSystemAction(ByteBuffer _bb)
	{
		return GetRootAsIExecAlertSystemAction(_bb, default);
	}

	public static IExecAlertSystemAction GetRootAsIExecAlertSystemAction(ByteBuffer _bb, IExecAlertSystemAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExecAlertSystemAction __assign(int _i, ByteBuffer _bb)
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

	public IEnableAlertArea OptionAsIEnableAlertArea()
	{
		return this.Option<IEnableAlertArea>().Value;
	}

	public IEnableAlertUi OptionAsIEnableAlertUi()
	{
		return this.Option<IEnableAlertUi>().Value;
	}

	public IModifyAlertValue OptionAsIModifyAlertValue()
	{
		return this.Option<IModifyAlertValue>().Value;
	}

	public ISetAlertUiVisible OptionAsISetAlertUiVisible()
	{
		return this.Option<ISetAlertUiVisible>().Value;
	}

	public static Offset<IExecAlertSystemAction> CreateIExecAlertSystemAction(FlatBufferBuilder builder, TAlertSystemOption Option_type = TAlertSystemOption.NONE, int OptionOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOption(builder, OptionOffset);
		AddOptionType(builder, Option_type);
		return EndIExecAlertSystemAction(builder);
	}

	public static void StartIExecAlertSystemAction(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddOptionType(FlatBufferBuilder builder, TAlertSystemOption optionType)
	{
		builder.AddByte(0, (byte)optionType, (byte)0);
	}

	public static void AddOption(FlatBufferBuilder builder, int optionOffset)
	{
		builder.AddOffset(1, optionOffset, 0);
	}

	public static Offset<IExecAlertSystemAction> EndIExecAlertSystemAction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExecAlertSystemAction>(builder.EndTable());
	}

	public IExecAlertSystemActionT UnPack()
	{
		IExecAlertSystemActionT execAlertSystemActionT = new IExecAlertSystemActionT();
		UnPackTo(execAlertSystemActionT);
		return execAlertSystemActionT;
	}

	public void UnPackTo(IExecAlertSystemActionT _o)
	{
		_o.Option = new TAlertSystemOptionUnion();
		_o.Option.Type = OptionType;
		switch (OptionType)
		{
		case TAlertSystemOption.IEnableAlertArea:
			_o.Option.Value = (this.Option<IEnableAlertArea>().HasValue ? this.Option<IEnableAlertArea>().Value.UnPack() : null);
			break;
		case TAlertSystemOption.IEnableAlertUi:
			_o.Option.Value = (this.Option<IEnableAlertUi>().HasValue ? this.Option<IEnableAlertUi>().Value.UnPack() : null);
			break;
		case TAlertSystemOption.IModifyAlertValue:
			_o.Option.Value = (this.Option<IModifyAlertValue>().HasValue ? this.Option<IModifyAlertValue>().Value.UnPack() : null);
			break;
		case TAlertSystemOption.ISetAlertUiVisible:
			_o.Option.Value = (this.Option<ISetAlertUiVisible>().HasValue ? this.Option<ISetAlertUiVisible>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IExecAlertSystemAction> Pack(FlatBufferBuilder builder, IExecAlertSystemActionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TAlertSystemOption option_type = ((_o.Option != null) ? _o.Option.Type : TAlertSystemOption.NONE);
		int optionOffset = ((_o.Option != null) ? TAlertSystemOptionUnion.Pack(builder, _o.Option) : 0);
		return CreateIExecAlertSystemAction(builder, option_type, optionOffset);
	}
}
