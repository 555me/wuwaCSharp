using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorRadioUiFunction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnableFunctionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnableFunctionType.TeleportDungeon;
			}
			return (EEnableFunctionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TMotorRadioOperationRestriction DisplayModeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TMotorRadioOperationRestriction.NONE;
			}
			return (TMotorRadioOperationRestriction)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMotorRadioUiFunction GetRootAsIMotorRadioUiFunction(ByteBuffer _bb)
	{
		return GetRootAsIMotorRadioUiFunction(_bb, default);
	}

	public static IMotorRadioUiFunction GetRootAsIMotorRadioUiFunction(ByteBuffer _bb, IMotorRadioUiFunction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorRadioUiFunction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? DisplayMode<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDisableAllMotorRadioOperation DisplayModeAsIDisableAllMotorRadioOperation()
	{
		return this.DisplayMode<IDisableAllMotorRadioOperation>().Value;
	}

	public IDisableInRangeMotorRadioOperation DisplayModeAsIDisableInRangeMotorRadioOperation()
	{
		return this.DisplayMode<IDisableInRangeMotorRadioOperation>().Value;
	}

	public IEnableAllMotorRadioOperation DisplayModeAsIEnableAllMotorRadioOperation()
	{
		return this.DisplayMode<IEnableAllMotorRadioOperation>().Value;
	}

	public IEnableInRangeMotorRadioOperation DisplayModeAsIEnableInRangeMotorRadioOperation()
	{
		return this.DisplayMode<IEnableInRangeMotorRadioOperation>().Value;
	}

	public static Offset<IMotorRadioUiFunction> CreateIMotorRadioUiFunction(FlatBufferBuilder builder, EEnableFunctionType Type = EEnableFunctionType.TeleportDungeon, TMotorRadioOperationRestriction DisplayMode_type = TMotorRadioOperationRestriction.NONE, int DisplayModeOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDisplayMode(builder, DisplayModeOffset);
		AddDisplayModeType(builder, DisplayMode_type);
		AddType(builder, Type);
		return EndIMotorRadioUiFunction(builder);
	}

	public static void StartIMotorRadioUiFunction(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EEnableFunctionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDisplayModeType(FlatBufferBuilder builder, TMotorRadioOperationRestriction displayModeType)
	{
		builder.AddByte(1, (byte)displayModeType, (byte)0);
	}

	public static void AddDisplayMode(FlatBufferBuilder builder, int displayModeOffset)
	{
		builder.AddOffset(2, displayModeOffset, 0);
	}

	public static Offset<IMotorRadioUiFunction> EndIMotorRadioUiFunction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorRadioUiFunction>(builder.EndTable());
	}

	public IMotorRadioUiFunctionT UnPack()
	{
		IMotorRadioUiFunctionT motorRadioUiFunctionT = new IMotorRadioUiFunctionT();
		UnPackTo(motorRadioUiFunctionT);
		return motorRadioUiFunctionT;
	}

	public void UnPackTo(IMotorRadioUiFunctionT _o)
	{
		_o.Type = Type;
		_o.DisplayMode = new TMotorRadioOperationRestrictionUnion();
		_o.DisplayMode.Type = DisplayModeType;
		switch (DisplayModeType)
		{
		case TMotorRadioOperationRestriction.IDisableAllMotorRadioOperation:
			_o.DisplayMode.Value = (this.DisplayMode<IDisableAllMotorRadioOperation>().HasValue ? this.DisplayMode<IDisableAllMotorRadioOperation>().Value.UnPack() : null);
			break;
		case TMotorRadioOperationRestriction.IDisableInRangeMotorRadioOperation:
			_o.DisplayMode.Value = (this.DisplayMode<IDisableInRangeMotorRadioOperation>().HasValue ? this.DisplayMode<IDisableInRangeMotorRadioOperation>().Value.UnPack() : null);
			break;
		case TMotorRadioOperationRestriction.IEnableAllMotorRadioOperation:
			_o.DisplayMode.Value = (this.DisplayMode<IEnableAllMotorRadioOperation>().HasValue ? this.DisplayMode<IEnableAllMotorRadioOperation>().Value.UnPack() : null);
			break;
		case TMotorRadioOperationRestriction.IEnableInRangeMotorRadioOperation:
			_o.DisplayMode.Value = (this.DisplayMode<IEnableInRangeMotorRadioOperation>().HasValue ? this.DisplayMode<IEnableInRangeMotorRadioOperation>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IMotorRadioUiFunction> Pack(FlatBufferBuilder builder, IMotorRadioUiFunctionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TMotorRadioOperationRestriction displayMode_type = ((_o.DisplayMode != null) ? _o.DisplayMode.Type : TMotorRadioOperationRestriction.NONE);
		int displayModeOffset = ((_o.DisplayMode != null) ? TMotorRadioOperationRestrictionUnion.Pack(builder, _o.DisplayMode) : 0);
		return CreateIMotorRadioUiFunction(builder, _o.Type, displayMode_type, displayModeOffset);
	}
}
