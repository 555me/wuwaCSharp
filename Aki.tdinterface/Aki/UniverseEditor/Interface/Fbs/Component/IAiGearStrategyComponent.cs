using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAiGearStrategyComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TAiGearStrategy StrategyTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TAiGearStrategy.NONE;
			}
			return (TAiGearStrategy)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAiGearStrategyComponent GetRootAsIAiGearStrategyComponent(ByteBuffer _bb)
	{
		return GetRootAsIAiGearStrategyComponent(_bb, default);
	}

	public static IAiGearStrategyComponent GetRootAsIAiGearStrategyComponent(ByteBuffer _bb, IAiGearStrategyComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAiGearStrategyComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? StrategyType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRaceStrategy StrategyTypeAsIRaceStrategy()
	{
		return this.StrategyType<IRaceStrategy>().Value;
	}

	public IRenjuStrategy StrategyTypeAsIRenjuStrategy()
	{
		return this.StrategyType<IRenjuStrategy>().Value;
	}

	public static Offset<IAiGearStrategyComponent> CreateIAiGearStrategyComponent(FlatBufferBuilder builder, bool Disabled = false, TAiGearStrategy StrategyType_type = TAiGearStrategy.NONE, int StrategyTypeOffset = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddStrategyType(builder, StrategyTypeOffset);
		AddNullMask(builder, NullMask);
		AddStrategyTypeType(builder, StrategyType_type);
		AddDisabled(builder, Disabled);
		return EndIAiGearStrategyComponent(builder);
	}

	public static void StartIAiGearStrategyComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddStrategyTypeType(FlatBufferBuilder builder, TAiGearStrategy strategyTypeType)
	{
		builder.AddByte(1, (byte)strategyTypeType, (byte)0);
	}

	public static void AddStrategyType(FlatBufferBuilder builder, int strategyTypeOffset)
	{
		builder.AddOffset(2, strategyTypeOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IAiGearStrategyComponent> EndIAiGearStrategyComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAiGearStrategyComponent>(builder.EndTable());
	}

	public IAiGearStrategyComponentT UnPack()
	{
		IAiGearStrategyComponentT aiGearStrategyComponentT = new IAiGearStrategyComponentT();
		UnPackTo(aiGearStrategyComponentT);
		return aiGearStrategyComponentT;
	}

	public void UnPackTo(IAiGearStrategyComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.StrategyType = new TAiGearStrategyUnion();
		_o.StrategyType.Type = StrategyTypeType;
		switch (StrategyTypeType)
		{
		case TAiGearStrategy.IRaceStrategy:
			_o.StrategyType.Value = (this.StrategyType<IRaceStrategy>().HasValue ? this.StrategyType<IRaceStrategy>().Value.UnPack() : null);
			break;
		case TAiGearStrategy.IRenjuStrategy:
			_o.StrategyType.Value = (this.StrategyType<IRenjuStrategy>().HasValue ? this.StrategyType<IRenjuStrategy>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IAiGearStrategyComponent> Pack(FlatBufferBuilder builder, IAiGearStrategyComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TAiGearStrategy strategyType_type = ((_o.StrategyType != null) ? _o.StrategyType.Type : TAiGearStrategy.NONE);
		int strategyTypeOffset = ((_o.StrategyType != null) ? TAiGearStrategyUnion.Pack(builder, _o.StrategyType) : 0);
		return CreateIAiGearStrategyComponent(builder, _o.Disabled, strategyType_type, strategyTypeOffset, _o.NullMask);
	}
}
