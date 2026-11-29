using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IReceiveTelecomChildQuestCondition : IFlatbufferObject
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

	public int TelecomId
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

	public bool IsAutoAnswer
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static IReceiveTelecomChildQuestCondition GetRootAsIReceiveTelecomChildQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsIReceiveTelecomChildQuestCondition(_bb, default);
	}

	public static IReceiveTelecomChildQuestCondition GetRootAsIReceiveTelecomChildQuestCondition(ByteBuffer _bb, IReceiveTelecomChildQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReceiveTelecomChildQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IReceiveTelecomChildQuestCondition> CreateIReceiveTelecomChildQuestCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), int TelecomId = 0, bool IsAutoAnswer = false, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTelecomId(builder, TelecomId);
		AddPreConditions(builder, PreConditionsOffset);
		AddNullMask(builder, NullMask);
		AddIsAutoAnswer(builder, IsAutoAnswer);
		AddType(builder, Type);
		return EndIReceiveTelecomChildQuestCondition(builder);
	}

	public static void StartIReceiveTelecomChildQuestCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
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

	public static void AddTelecomId(FlatBufferBuilder builder, int telecomId)
	{
		builder.AddInt(2, telecomId, 0);
	}

	public static void AddIsAutoAnswer(FlatBufferBuilder builder, bool isAutoAnswer)
	{
		builder.AddBool(3, isAutoAnswer, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IReceiveTelecomChildQuestCondition> EndIReceiveTelecomChildQuestCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReceiveTelecomChildQuestCondition>(builder.EndTable());
	}

	public IReceiveTelecomChildQuestConditionT UnPack()
	{
		IReceiveTelecomChildQuestConditionT receiveTelecomChildQuestConditionT = new IReceiveTelecomChildQuestConditionT();
		UnPackTo(receiveTelecomChildQuestConditionT);
		return receiveTelecomChildQuestConditionT;
	}

	public void UnPackTo(IReceiveTelecomChildQuestConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.TelecomId = TelecomId;
		_o.IsAutoAnswer = IsAutoAnswer;
		_o.NullMask = NullMask;
	}

	public static Offset<IReceiveTelecomChildQuestCondition> Pack(FlatBufferBuilder builder, IReceiveTelecomChildQuestConditionT _o)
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
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		return CreateIReceiveTelecomChildQuestCondition(builder, _o.Type, preConditionsOffset, _o.TelecomId, _o.IsAutoAnswer, _o.NullMask);
	}
}
