using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IConstraintValueClamp : IFlatbufferObject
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

	public float MaxValue
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IConstraintValueClamp GetRootAsIConstraintValueClamp(ByteBuffer _bb)
	{
		return GetRootAsIConstraintValueClamp(_bb, default);
	}

	public static IConstraintValueClamp GetRootAsIConstraintValueClamp(ByteBuffer _bb, IConstraintValueClamp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConstraintValueClamp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IConstraintValueClamp> CreateIConstraintValueClamp(FlatBufferBuilder builder, EConstraintValueType Type = EConstraintValueType.Max, float MinValue = 0f, float MaxValue = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMaxValue(builder, MaxValue);
		AddMinValue(builder, MinValue);
		AddType(builder, Type);
		return EndIConstraintValueClamp(builder);
	}

	public static void StartIConstraintValueClamp(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EConstraintValueType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMinValue(FlatBufferBuilder builder, float minValue)
	{
		builder.AddFloat(1, minValue, 0.0);
	}

	public static void AddMaxValue(FlatBufferBuilder builder, float maxValue)
	{
		builder.AddFloat(2, maxValue, 0.0);
	}

	public static Offset<IConstraintValueClamp> EndIConstraintValueClamp(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConstraintValueClamp>(builder.EndTable());
	}

	public IConstraintValueClampT UnPack()
	{
		IConstraintValueClampT constraintValueClampT = new IConstraintValueClampT();
		UnPackTo(constraintValueClampT);
		return constraintValueClampT;
	}

	public void UnPackTo(IConstraintValueClampT _o)
	{
		_o.Type = Type;
		_o.MinValue = MinValue;
		_o.MaxValue = MaxValue;
	}

	public static Offset<IConstraintValueClamp> Pack(FlatBufferBuilder builder, IConstraintValueClampT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIConstraintValueClamp(builder, _o.Type, _o.MinValue, _o.MaxValue);
	}
}
