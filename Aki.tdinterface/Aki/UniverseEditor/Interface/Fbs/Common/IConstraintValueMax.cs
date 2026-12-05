using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IConstraintValueMax : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EConstraintValueType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EConstraintValueType.Max;
			}
			return (EConstraintValueType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float MaxValue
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

	public static IConstraintValueMax GetRootAsIConstraintValueMax(ByteBuffer _bb)
	{
		return GetRootAsIConstraintValueMax(_bb, default);
	}

	public static IConstraintValueMax GetRootAsIConstraintValueMax(ByteBuffer _bb, IConstraintValueMax obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConstraintValueMax __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IConstraintValueMax> CreateIConstraintValueMax(FlatBufferBuilder builder, EConstraintValueType Type = EConstraintValueType.Max, float MaxValue = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMaxValue(builder, MaxValue);
		AddType(builder, Type);
		return EndIConstraintValueMax(builder);
	}

	public static void StartIConstraintValueMax(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EConstraintValueType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMaxValue(FlatBufferBuilder builder, float maxValue)
	{
		builder.AddFloat(1, maxValue, 0.0);
	}

	public static Offset<IConstraintValueMax> EndIConstraintValueMax(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConstraintValueMax>(builder.EndTable());
	}

	public IConstraintValueMaxT UnPack()
	{
		IConstraintValueMaxT constraintValueMaxT = new IConstraintValueMaxT();
		UnPackTo(constraintValueMaxT);
		return constraintValueMaxT;
	}

	public void UnPackTo(IConstraintValueMaxT _o)
	{
		_o.Type = Type;
		_o.MaxValue = MaxValue;
	}

	public static Offset<IConstraintValueMax> Pack(FlatBufferBuilder builder, IConstraintValueMaxT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIConstraintValueMax(builder, _o.Type, _o.MaxValue);
	}
}
