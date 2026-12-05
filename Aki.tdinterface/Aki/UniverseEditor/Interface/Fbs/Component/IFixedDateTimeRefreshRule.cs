using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFixedDateTimeRefreshRule : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERefreshRule Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERefreshRule.CD;
			}
			return (ERefreshRule)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Hours
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Minutes
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Seconds
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RefreshRate
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IFixedDateTimeRefreshRule GetRootAsIFixedDateTimeRefreshRule(ByteBuffer _bb)
	{
		return GetRootAsIFixedDateTimeRefreshRule(_bb, default);
	}

	public static IFixedDateTimeRefreshRule GetRootAsIFixedDateTimeRefreshRule(ByteBuffer _bb, IFixedDateTimeRefreshRule obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFixedDateTimeRefreshRule __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFixedDateTimeRefreshRule> CreateIFixedDateTimeRefreshRule(FlatBufferBuilder builder, ERefreshRule Type = ERefreshRule.CD, int Hours = 0, int Minutes = 0, int Seconds = 0, int RefreshRate = 0, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddCondition(builder, ConditionOffset);
		AddRefreshRate(builder, RefreshRate);
		AddSeconds(builder, Seconds);
		AddMinutes(builder, Minutes);
		AddHours(builder, Hours);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIFixedDateTimeRefreshRule(builder);
	}

	public static void StartIFixedDateTimeRefreshRule(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, ERefreshRule type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHours(FlatBufferBuilder builder, int hours)
	{
		builder.AddInt(1, hours, 0);
	}

	public static void AddMinutes(FlatBufferBuilder builder, int minutes)
	{
		builder.AddInt(2, minutes, 0);
	}

	public static void AddSeconds(FlatBufferBuilder builder, int seconds)
	{
		builder.AddInt(3, seconds, 0);
	}

	public static void AddRefreshRate(FlatBufferBuilder builder, int refreshRate)
	{
		builder.AddInt(4, refreshRate, 0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, conditionOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IFixedDateTimeRefreshRule> EndIFixedDateTimeRefreshRule(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFixedDateTimeRefreshRule>(builder.EndTable());
	}

	public IFixedDateTimeRefreshRuleT UnPack()
	{
		IFixedDateTimeRefreshRuleT fixedDateTimeRefreshRuleT = new IFixedDateTimeRefreshRuleT();
		UnPackTo(fixedDateTimeRefreshRuleT);
		return fixedDateTimeRefreshRuleT;
	}

	public void UnPackTo(IFixedDateTimeRefreshRuleT _o)
	{
		_o.Type = Type;
		_o.Hours = Hours;
		_o.Minutes = Minutes;
		_o.Seconds = Seconds;
		_o.RefreshRate = RefreshRate;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IFixedDateTimeRefreshRule> Pack(FlatBufferBuilder builder, IFixedDateTimeRefreshRuleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		return CreateIFixedDateTimeRefreshRule(builder, _o.Type, _o.Hours, _o.Minutes, _o.Seconds, _o.RefreshRate, conditionOffset, _o.NullMask);
	}
}
