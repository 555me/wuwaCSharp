using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckVehicleCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVehicleCondition ConditionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TVehicleCondition.NONE;
			}
			return (TVehicleCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckVehicleCondition GetRootAsICheckVehicleCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckVehicleCondition(_bb, default);
	}

	public static ICheckVehicleCondition GetRootAsICheckVehicleCondition(ByteBuffer _bb, ICheckVehicleCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckVehicleCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Condition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICheckIsPlayerUsingVehicle ConditionAsICheckIsPlayerUsingVehicle()
	{
		return this.Condition<ICheckIsPlayerUsingVehicle>().Value;
	}

	public ICheckIsUsingVehicle ConditionAsICheckIsUsingVehicle()
	{
		return this.Condition<ICheckIsUsingVehicle>().Value;
	}

	public ICheckVehicleSpeedCondition ConditionAsICheckVehicleSpeedCondition()
	{
		return this.Condition<ICheckVehicleSpeedCondition>().Value;
	}

	public ICheckVehicleTriggerAngleCondition ConditionAsICheckVehicleTriggerAngleCondition()
	{
		return this.Condition<ICheckVehicleTriggerAngleCondition>().Value;
	}

	public static Offset<ICheckVehicleCondition> CreateICheckVehicleCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, TVehicleCondition Condition_type = TVehicleCondition.NONE, int ConditionOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCondition(builder, ConditionOffset);
		AddConditionType(builder, Condition_type);
		AddType(builder, Type);
		return EndICheckVehicleCondition(builder);
	}

	public static void StartICheckVehicleCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConditionType(FlatBufferBuilder builder, TVehicleCondition conditionType)
	{
		builder.AddByte(1, (byte)conditionType, (byte)0);
	}

	public static void AddCondition(FlatBufferBuilder builder, int conditionOffset)
	{
		builder.AddOffset(2, conditionOffset, 0);
	}

	public static Offset<ICheckVehicleCondition> EndICheckVehicleCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckVehicleCondition>(builder.EndTable());
	}

	public ICheckVehicleConditionT UnPack()
	{
		ICheckVehicleConditionT checkVehicleConditionT = new ICheckVehicleConditionT();
		UnPackTo(checkVehicleConditionT);
		return checkVehicleConditionT;
	}

	public void UnPackTo(ICheckVehicleConditionT _o)
	{
		_o.Type = Type;
		_o.Condition = new TVehicleConditionUnion();
		_o.Condition.Type = ConditionType;
		switch (ConditionType)
		{
		case TVehicleCondition.ICheckIsPlayerUsingVehicle:
			_o.Condition.Value = (this.Condition<ICheckIsPlayerUsingVehicle>().HasValue ? this.Condition<ICheckIsPlayerUsingVehicle>().Value.UnPack() : null);
			break;
		case TVehicleCondition.ICheckIsUsingVehicle:
			_o.Condition.Value = (this.Condition<ICheckIsUsingVehicle>().HasValue ? this.Condition<ICheckIsUsingVehicle>().Value.UnPack() : null);
			break;
		case TVehicleCondition.ICheckVehicleSpeedCondition:
			_o.Condition.Value = (this.Condition<ICheckVehicleSpeedCondition>().HasValue ? this.Condition<ICheckVehicleSpeedCondition>().Value.UnPack() : null);
			break;
		case TVehicleCondition.ICheckVehicleTriggerAngleCondition:
			_o.Condition.Value = (this.Condition<ICheckVehicleTriggerAngleCondition>().HasValue ? this.Condition<ICheckVehicleTriggerAngleCondition>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICheckVehicleCondition> Pack(FlatBufferBuilder builder, ICheckVehicleConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVehicleCondition condition_type = ((_o.Condition != null) ? _o.Condition.Type : TVehicleCondition.NONE);
		int conditionOffset = ((_o.Condition != null) ? TVehicleConditionUnion.Pack(builder, _o.Condition) : 0);
		return CreateICheckVehicleCondition(builder, _o.Type, condition_type, conditionOffset);
	}
}
