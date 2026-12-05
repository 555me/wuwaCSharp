using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct ITimeDisplayParams : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITimeDisplayParams GetRootAsITimeDisplayParams(ByteBuffer _bb)
	{
		return GetRootAsITimeDisplayParams(_bb, default);
	}

	public static ITimeDisplayParams GetRootAsITimeDisplayParams(ByteBuffer _bb, ITimeDisplayParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeDisplayParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimeDisplayParams> CreateITimeDisplayParams(FlatBufferBuilder builder, ETimeDisplayDataSource Type = ETimeDisplayDataSource.Constant)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITimeDisplayParams(builder);
	}

	public static void StartITimeDisplayParams(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETimeDisplayDataSource type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITimeDisplayParams> EndITimeDisplayParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeDisplayParams>(builder.EndTable());
	}

	public ITimeDisplayParamsT UnPack()
	{
		ITimeDisplayParamsT timeDisplayParamsT = new ITimeDisplayParamsT();
		UnPackTo(timeDisplayParamsT);
		return timeDisplayParamsT;
	}

	public void UnPackTo(ITimeDisplayParamsT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITimeDisplayParams> Pack(FlatBufferBuilder builder, ITimeDisplayParamsT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITimeDisplayParams(builder, _o.Type);
	}
}
