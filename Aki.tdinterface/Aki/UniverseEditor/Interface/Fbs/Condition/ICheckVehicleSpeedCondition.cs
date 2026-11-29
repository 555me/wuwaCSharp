using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckVehicleSpeedCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVehicleConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVehicleConditionType.UsingVehicle;
			}
			return (EVehicleConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare CompareType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Speed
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

	public static ICheckVehicleSpeedCondition GetRootAsICheckVehicleSpeedCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckVehicleSpeedCondition(_bb, default);
	}

	public static ICheckVehicleSpeedCondition GetRootAsICheckVehicleSpeedCondition(ByteBuffer _bb, ICheckVehicleSpeedCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckVehicleSpeedCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckVehicleSpeedCondition> CreateICheckVehicleSpeedCondition(FlatBufferBuilder builder, EVehicleConditionType Type = EVehicleConditionType.UsingVehicle, ECompare CompareType = ECompare.Eq, float Speed = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSpeed(builder, Speed);
		AddCompareType(builder, CompareType);
		AddType(builder, Type);
		return EndICheckVehicleSpeedCondition(builder);
	}

	public static void StartICheckVehicleSpeedCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EVehicleConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompareType(FlatBufferBuilder builder, ECompare compareType)
	{
		builder.AddByte(1, (byte)compareType, (byte)0);
	}

	public static void AddSpeed(FlatBufferBuilder builder, float speed)
	{
		builder.AddFloat(2, speed, 0.0);
	}

	public static Offset<ICheckVehicleSpeedCondition> EndICheckVehicleSpeedCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckVehicleSpeedCondition>(builder.EndTable());
	}

	public ICheckVehicleSpeedConditionT UnPack()
	{
		ICheckVehicleSpeedConditionT checkVehicleSpeedConditionT = new ICheckVehicleSpeedConditionT();
		UnPackTo(checkVehicleSpeedConditionT);
		return checkVehicleSpeedConditionT;
	}

	public void UnPackTo(ICheckVehicleSpeedConditionT _o)
	{
		_o.Type = Type;
		_o.CompareType = CompareType;
		_o.Speed = Speed;
	}

	public static Offset<ICheckVehicleSpeedCondition> Pack(FlatBufferBuilder builder, ICheckVehicleSpeedConditionT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckVehicleSpeedCondition(builder, _o.Type, _o.CompareType, _o.Speed);
	}
}
