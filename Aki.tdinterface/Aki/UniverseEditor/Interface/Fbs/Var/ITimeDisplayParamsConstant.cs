using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct ITimeDisplayParamsConstant : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETimeDisplayDataSource Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETimeDisplayDataSource.Constant;
			}
			return (ETimeDisplayDataSource)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Value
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITimeDisplayParamsConstant GetRootAsITimeDisplayParamsConstant(ByteBuffer _bb)
	{
		return GetRootAsITimeDisplayParamsConstant(_bb, default);
	}

	public static ITimeDisplayParamsConstant GetRootAsITimeDisplayParamsConstant(ByteBuffer _bb, ITimeDisplayParamsConstant obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeDisplayParamsConstant __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimeDisplayParamsConstant> CreateITimeDisplayParamsConstant(FlatBufferBuilder builder, ETimeDisplayDataSource Type = ETimeDisplayDataSource.Constant, int Value = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddValue(builder, Value);
		AddType(builder, Type);
		return EndITimeDisplayParamsConstant(builder);
	}

	public static void StartITimeDisplayParamsConstant(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETimeDisplayDataSource type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddValue(FlatBufferBuilder builder, int value)
	{
		builder.AddInt(1, value, 0);
	}

	public static Offset<ITimeDisplayParamsConstant> EndITimeDisplayParamsConstant(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeDisplayParamsConstant>(builder.EndTable());
	}

	public ITimeDisplayParamsConstantT UnPack()
	{
		ITimeDisplayParamsConstantT timeDisplayParamsConstantT = new ITimeDisplayParamsConstantT();
		UnPackTo(timeDisplayParamsConstantT);
		return timeDisplayParamsConstantT;
	}

	public void UnPackTo(ITimeDisplayParamsConstantT _o)
	{
		_o.Type = Type;
		_o.Value = Value;
	}

	public static Offset<ITimeDisplayParamsConstant> Pack(FlatBufferBuilder builder, ITimeDisplayParamsConstantT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITimeDisplayParamsConstant(builder, _o.Type, _o.Value);
	}
}
