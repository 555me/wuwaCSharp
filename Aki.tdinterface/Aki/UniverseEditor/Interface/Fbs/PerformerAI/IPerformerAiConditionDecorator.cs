using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public struct IPerformerAiConditionDecorator : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPerformerAiDecoratorType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPerformerAiDecoratorType.Condition;
			}
			return (EPerformerAiDecoratorType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? Condition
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

	public bool Reverse
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EPerformerAiAbortType AbortType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EPerformerAiAbortType.None;
			}
			return (EPerformerAiAbortType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IPerformerAiConditionDecorator GetRootAsIPerformerAiConditionDecorator(ByteBuffer _bb)
	{
		return GetRootAsIPerformerAiConditionDecorator(_bb, default);
	}

	public static IPerformerAiConditionDecorator GetRootAsIPerformerAiConditionDecorator(ByteBuffer _bb, IPerformerAiConditionDecorator obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPerformerAiConditionDecorator __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPerformerAiConditionDecorator> CreateIPerformerAiConditionDecorator(FlatBufferBuilder builder, EPerformerAiDecoratorType Type = EPerformerAiDecoratorType.Condition, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), bool Reverse = false, EPerformerAiAbortType AbortType = EPerformerAiAbortType.None, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddCondition(builder, ConditionOffset);
		AddNullMask(builder, NullMask);
		AddAbortType(builder, AbortType);
		AddReverse(builder, Reverse);
		AddType(builder, Type);
		return EndIPerformerAiConditionDecorator(builder);
	}

	public static void StartIPerformerAiConditionDecorator(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EPerformerAiDecoratorType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionOffset.Value, 0);
	}

	public static void AddReverse(FlatBufferBuilder builder, bool reverse)
	{
		builder.AddBool(2, reverse, false);
	}

	public static void AddAbortType(FlatBufferBuilder builder, EPerformerAiAbortType abortType)
	{
		builder.AddByte(3, (byte)abortType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IPerformerAiConditionDecorator> EndIPerformerAiConditionDecorator(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPerformerAiConditionDecorator>(builder.EndTable());
	}

	public IPerformerAiConditionDecoratorT UnPack()
	{
		IPerformerAiConditionDecoratorT performerAiConditionDecoratorT = new IPerformerAiConditionDecoratorT();
		UnPackTo(performerAiConditionDecoratorT);
		return performerAiConditionDecoratorT;
	}

	public void UnPackTo(IPerformerAiConditionDecoratorT _o)
	{
		_o.Type = Type;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.Reverse = Reverse;
		_o.AbortType = AbortType;
		_o.NullMask = NullMask;
	}

	public static Offset<IPerformerAiConditionDecorator> Pack(FlatBufferBuilder builder, IPerformerAiConditionDecoratorT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		return CreateIPerformerAiConditionDecorator(builder, _o.Type, conditionOffset, _o.Reverse, _o.AbortType, _o.NullMask);
	}
}
