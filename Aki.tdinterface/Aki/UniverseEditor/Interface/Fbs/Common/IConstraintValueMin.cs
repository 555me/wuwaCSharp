using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IConstraintValueMin : IFlatbufferObject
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

	public float MinValue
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

	public static IConstraintValueMin GetRootAsIConstraintValueMin(ByteBuffer _bb)
	{
		return GetRootAsIConstraintValueMin(_bb, default);
	}

	public static IConstraintValueMin GetRootAsIConstraintValueMin(ByteBuffer _bb, IConstraintValueMin obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConstraintValueMin __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IConstraintValueMin> CreateIConstraintValueMin(FlatBufferBuilder builder, EConstraintValueType Type = EConstraintValueType.Max, float MinValue = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMinValue(builder, MinValue);
		AddType(builder, Type);
		return EndIConstraintValueMin(builder);
	}

	public static void StartIConstraintValueMin(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EConstraintValueType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMinValue(FlatBufferBuilder builder, float minValue)
	{
		builder.AddFloat(1, minValue, 0.0);
	}

	public static Offset<IConstraintValueMin> EndIConstraintValueMin(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConstraintValueMin>(builder.EndTable());
	}

	public IConstraintValueMinT UnPack()
	{
		IConstraintValueMinT constraintValueMinT = new IConstraintValueMinT();
		UnPackTo(constraintValueMinT);
		return constraintValueMinT;
	}

	public void UnPackTo(IConstraintValueMinT _o)
	{
		_o.Type = Type;
		_o.MinValue = MinValue;
	}

	public static Offset<IConstraintValueMin> Pack(FlatBufferBuilder builder, IConstraintValueMinT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIConstraintValueMin(builder, _o.Type, _o.MinValue);
	}
}
