using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IReadPhoneMessageQuestCondition : IFlatbufferObject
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

	public int PhoneMessageId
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

	public ICompleteMessageQuestCondition? ProgressType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ICompleteMessageQuestCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IReadPhoneMessageQuestCondition GetRootAsIReadPhoneMessageQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsIReadPhoneMessageQuestCondition(_bb, default);
	}

	public static IReadPhoneMessageQuestCondition GetRootAsIReadPhoneMessageQuestCondition(ByteBuffer _bb, IReadPhoneMessageQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReadPhoneMessageQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IReadPhoneMessageQuestCondition> CreateIReadPhoneMessageQuestCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), int PhoneMessageId = 0, Offset<ICompleteMessageQuestCondition> ProgressTypeOffset = default(Offset<ICompleteMessageQuestCondition>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddProgressType(builder, ProgressTypeOffset);
		AddPhoneMessageId(builder, PhoneMessageId);
		AddPreConditions(builder, PreConditionsOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIReadPhoneMessageQuestCondition(builder);
	}

	public static void StartIReadPhoneMessageQuestCondition(FlatBufferBuilder builder)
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

	public static void AddPhoneMessageId(FlatBufferBuilder builder, int phoneMessageId)
	{
		builder.AddInt(2, phoneMessageId, 0);
	}

	public static void AddProgressType(FlatBufferBuilder builder, Offset<ICompleteMessageQuestCondition> progressTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, progressTypeOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IReadPhoneMessageQuestCondition> EndIReadPhoneMessageQuestCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReadPhoneMessageQuestCondition>(builder.EndTable());
	}

	public IReadPhoneMessageQuestConditionT UnPack()
	{
		IReadPhoneMessageQuestConditionT readPhoneMessageQuestConditionT = new IReadPhoneMessageQuestConditionT();
		UnPackTo(readPhoneMessageQuestConditionT);
		return readPhoneMessageQuestConditionT;
	}

	public void UnPackTo(IReadPhoneMessageQuestConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.PhoneMessageId = PhoneMessageId;
		_o.ProgressType = (ProgressType.HasValue ? ProgressType.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IReadPhoneMessageQuestCondition> Pack(FlatBufferBuilder builder, IReadPhoneMessageQuestConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		Offset<ICompleteMessageQuestCondition> progressTypeOffset = ((_o.ProgressType == null) ? default(Offset<ICompleteMessageQuestCondition>) : ICompleteMessageQuestCondition.Pack(builder, _o.ProgressType));
		return CreateIReadPhoneMessageQuestCondition(builder, _o.Type, preConditionsOffset, _o.PhoneMessageId, progressTypeOffset, _o.NullMask);
	}
}
