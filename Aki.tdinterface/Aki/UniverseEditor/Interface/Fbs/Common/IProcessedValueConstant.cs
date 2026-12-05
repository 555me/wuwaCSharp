using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IProcessedValueConstant : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EProcessedValueType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EProcessedValueType.Constant;
			}
			return (EProcessedValueType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Value
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IProcessedValueConstant GetRootAsIProcessedValueConstant(ByteBuffer _bb)
	{
		return GetRootAsIProcessedValueConstant(_bb, default);
	}

	public static IProcessedValueConstant GetRootAsIProcessedValueConstant(ByteBuffer _bb, IProcessedValueConstant obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProcessedValueConstant __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IProcessedValueConstant> CreateIProcessedValueConstant(FlatBufferBuilder builder, EProcessedValueType Type = EProcessedValueType.Constant, float Value = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddValue(builder, Value);
		AddType(builder, Type);
		return EndIProcessedValueConstant(builder);
	}

	public static void StartIProcessedValueConstant(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EProcessedValueType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddValue(FlatBufferBuilder builder, float value)
	{
		builder.AddFloat(1, value, 0.0);
	}

	public static Offset<IProcessedValueConstant> EndIProcessedValueConstant(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IProcessedValueConstant>(builder.EndTable());
	}

	public IProcessedValueConstantT UnPack()
	{
		IProcessedValueConstantT processedValueConstantT = new IProcessedValueConstantT();
		UnPackTo(processedValueConstantT);
		return processedValueConstantT;
	}

	public void UnPackTo(IProcessedValueConstantT _o)
	{
		_o.Type = Type;
		_o.Value = Value;
	}

	public static Offset<IProcessedValueConstant> Pack(FlatBufferBuilder builder, IProcessedValueConstantT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIProcessedValueConstant(builder, _o.Type, _o.Value);
	}
}
