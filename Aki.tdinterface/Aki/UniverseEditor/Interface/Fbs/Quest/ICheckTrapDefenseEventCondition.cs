using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICheckTrapDefenseEventCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TCheckTrapDefenseEvent ConfigType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TCheckTrapDefenseEvent.NONE;
			}
			return (TCheckTrapDefenseEvent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckTrapDefenseEventCondition GetRootAsICheckTrapDefenseEventCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckTrapDefenseEventCondition(_bb, default);
	}

	public static ICheckTrapDefenseEventCondition GetRootAsICheckTrapDefenseEventCondition(ByteBuffer _bb, ICheckTrapDefenseEventCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckTrapDefenseEventCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICheckTrapDefenseBdBuffQualityUp ConfigAsICheckTrapDefenseBdBuffQualityUp()
	{
		return this.Config<ICheckTrapDefenseBdBuffQualityUp>().Value;
	}

	public ICheckTrapDefenseEventMonsterKilled ConfigAsICheckTrapDefenseEventMonsterKilled()
	{
		return this.Config<ICheckTrapDefenseEventMonsterKilled>().Value;
	}

	public static Offset<ICheckTrapDefenseEventCondition> CreateICheckTrapDefenseEventCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), TCheckTrapDefenseEvent Config_type = TCheckTrapDefenseEvent.NONE, int ConfigOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddConfig(builder, ConfigOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddConfigType(builder, Config_type);
		AddType(builder, Type);
		return EndICheckTrapDefenseEventCondition(builder);
	}

	public static void StartICheckTrapDefenseEventCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TCheckTrapDefenseEvent configType)
	{
		builder.AddByte(2, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(3, configOffset, 0);
	}

	public static Offset<ICheckTrapDefenseEventCondition> EndICheckTrapDefenseEventCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckTrapDefenseEventCondition>(builder.EndTable());
	}

	public ICheckTrapDefenseEventConditionT UnPack()
	{
		ICheckTrapDefenseEventConditionT checkTrapDefenseEventConditionT = new ICheckTrapDefenseEventConditionT();
		UnPackTo(checkTrapDefenseEventConditionT);
		return checkTrapDefenseEventConditionT;
	}

	public void UnPackTo(ICheckTrapDefenseEventConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.Config = new TCheckTrapDefenseEventUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TCheckTrapDefenseEvent.ICheckTrapDefenseBdBuffQualityUp:
			_o.Config.Value = (this.Config<ICheckTrapDefenseBdBuffQualityUp>().HasValue ? this.Config<ICheckTrapDefenseBdBuffQualityUp>().Value.UnPack() : null);
			break;
		case TCheckTrapDefenseEvent.ICheckTrapDefenseEventMonsterKilled:
			_o.Config.Value = (this.Config<ICheckTrapDefenseEventMonsterKilled>().HasValue ? this.Config<ICheckTrapDefenseEventMonsterKilled>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICheckTrapDefenseEventCondition> Pack(FlatBufferBuilder builder, ICheckTrapDefenseEventConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		TCheckTrapDefenseEvent config_type = ((_o.Config != null) ? _o.Config.Type : TCheckTrapDefenseEvent.NONE);
		int configOffset = ((_o.Config != null) ? TCheckTrapDefenseEventUnion.Pack(builder, _o.Config) : 0);
		return CreateICheckTrapDefenseEventCondition(builder, _o.Type, preConditionsOffset, config_type, configOffset);
	}
}
