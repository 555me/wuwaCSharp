using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IUseWeatherSwitchCondition : IFlatbufferObject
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

	public TUseWeatherSwitchCondition CheckTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TUseWeatherSwitchCondition.NONE;
			}
			return (TUseWeatherSwitchCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUseWeatherSwitchCondition GetRootAsIUseWeatherSwitchCondition(ByteBuffer _bb)
	{
		return GetRootAsIUseWeatherSwitchCondition(_bb, default);
	}

	public static IUseWeatherSwitchCondition GetRootAsIUseWeatherSwitchCondition(ByteBuffer _bb, IUseWeatherSwitchCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUseWeatherSwitchCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CheckType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IUseWeatherSwitchConditionAnyWeather CheckTypeAsIUseWeatherSwitchConditionAnyWeather()
	{
		return this.CheckType<IUseWeatherSwitchConditionAnyWeather>().Value;
	}

	public IUseWeatherSwitchConditionSpecifiedWeather CheckTypeAsIUseWeatherSwitchConditionSpecifiedWeather()
	{
		return this.CheckType<IUseWeatherSwitchConditionSpecifiedWeather>().Value;
	}

	public static Offset<IUseWeatherSwitchCondition> CreateIUseWeatherSwitchCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), TUseWeatherSwitchCondition CheckType_type = TUseWeatherSwitchCondition.NONE, int CheckTypeOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCheckType(builder, CheckTypeOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddCheckTypeType(builder, CheckType_type);
		AddType(builder, Type);
		return EndIUseWeatherSwitchCondition(builder);
	}

	public static void StartIUseWeatherSwitchCondition(FlatBufferBuilder builder)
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

	public static void AddCheckTypeType(FlatBufferBuilder builder, TUseWeatherSwitchCondition checkTypeType)
	{
		builder.AddByte(2, (byte)checkTypeType, (byte)0);
	}

	public static void AddCheckType(FlatBufferBuilder builder, int checkTypeOffset)
	{
		builder.AddOffset(3, checkTypeOffset, 0);
	}

	public static Offset<IUseWeatherSwitchCondition> EndIUseWeatherSwitchCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUseWeatherSwitchCondition>(builder.EndTable());
	}

	public IUseWeatherSwitchConditionT UnPack()
	{
		IUseWeatherSwitchConditionT useWeatherSwitchConditionT = new IUseWeatherSwitchConditionT();
		UnPackTo(useWeatherSwitchConditionT);
		return useWeatherSwitchConditionT;
	}

	public void UnPackTo(IUseWeatherSwitchConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.CheckType = new TUseWeatherSwitchConditionUnion();
		_o.CheckType.Type = CheckTypeType;
		switch (CheckTypeType)
		{
		case TUseWeatherSwitchCondition.IUseWeatherSwitchConditionAnyWeather:
			_o.CheckType.Value = (this.CheckType<IUseWeatherSwitchConditionAnyWeather>().HasValue ? this.CheckType<IUseWeatherSwitchConditionAnyWeather>().Value.UnPack() : null);
			break;
		case TUseWeatherSwitchCondition.IUseWeatherSwitchConditionSpecifiedWeather:
			_o.CheckType.Value = (this.CheckType<IUseWeatherSwitchConditionSpecifiedWeather>().HasValue ? this.CheckType<IUseWeatherSwitchConditionSpecifiedWeather>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IUseWeatherSwitchCondition> Pack(FlatBufferBuilder builder, IUseWeatherSwitchConditionT _o)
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
		TUseWeatherSwitchCondition checkType_type = ((_o.CheckType != null) ? _o.CheckType.Type : TUseWeatherSwitchCondition.NONE);
		int checkTypeOffset = ((_o.CheckType != null) ? TUseWeatherSwitchConditionUnion.Pack(builder, _o.CheckType) : 0);
		return CreateIUseWeatherSwitchCondition(builder, _o.Type, preConditionsOffset, checkType_type, checkTypeOffset);
	}
}
