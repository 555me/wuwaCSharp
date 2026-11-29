using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckVehicleTriggerAngleCondition : IFlatbufferObject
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

	public float HorizontalAngle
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

	public float VerticalAngle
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

	public static ICheckVehicleTriggerAngleCondition GetRootAsICheckVehicleTriggerAngleCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckVehicleTriggerAngleCondition(_bb, default);
	}

	public static ICheckVehicleTriggerAngleCondition GetRootAsICheckVehicleTriggerAngleCondition(ByteBuffer _bb, ICheckVehicleTriggerAngleCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckVehicleTriggerAngleCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckVehicleTriggerAngleCondition> CreateICheckVehicleTriggerAngleCondition(FlatBufferBuilder builder, EVehicleConditionType Type = EVehicleConditionType.UsingVehicle, float HorizontalAngle = 0f, float VerticalAngle = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddVerticalAngle(builder, VerticalAngle);
		AddHorizontalAngle(builder, HorizontalAngle);
		AddType(builder, Type);
		return EndICheckVehicleTriggerAngleCondition(builder);
	}

	public static void StartICheckVehicleTriggerAngleCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EVehicleConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHorizontalAngle(FlatBufferBuilder builder, float horizontalAngle)
	{
		builder.AddFloat(1, horizontalAngle, 0.0);
	}

	public static void AddVerticalAngle(FlatBufferBuilder builder, float verticalAngle)
	{
		builder.AddFloat(2, verticalAngle, 0.0);
	}

	public static Offset<ICheckVehicleTriggerAngleCondition> EndICheckVehicleTriggerAngleCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckVehicleTriggerAngleCondition>(builder.EndTable());
	}

	public ICheckVehicleTriggerAngleConditionT UnPack()
	{
		ICheckVehicleTriggerAngleConditionT checkVehicleTriggerAngleConditionT = new ICheckVehicleTriggerAngleConditionT();
		UnPackTo(checkVehicleTriggerAngleConditionT);
		return checkVehicleTriggerAngleConditionT;
	}

	public void UnPackTo(ICheckVehicleTriggerAngleConditionT _o)
	{
		_o.Type = Type;
		_o.HorizontalAngle = HorizontalAngle;
		_o.VerticalAngle = VerticalAngle;
	}

	public static Offset<ICheckVehicleTriggerAngleCondition> Pack(FlatBufferBuilder builder, ICheckVehicleTriggerAngleConditionT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckVehicleTriggerAngleCondition(builder, _o.Type, _o.HorizontalAngle, _o.VerticalAngle);
	}
}
