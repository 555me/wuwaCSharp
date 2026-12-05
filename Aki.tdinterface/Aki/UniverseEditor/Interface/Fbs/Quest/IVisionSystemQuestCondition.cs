using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IVisionSystemQuestCondition : IFlatbufferObject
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

	public TVisionSystemQuest QuestType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TVisionSystemQuest.NONE;
			}
			return (TVisionSystemQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisionSystemQuestCondition GetRootAsIVisionSystemQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsIVisionSystemQuestCondition(_bb, default);
	}

	public static IVisionSystemQuestCondition GetRootAsIVisionSystemQuestCondition(ByteBuffer _bb, IVisionSystemQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisionSystemQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Quest<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IVisionSystemQuestDoIdentify QuestAsIVisionSystemQuestDoIdentify()
	{
		return this.Quest<IVisionSystemQuestDoIdentify>().Value;
	}

	public IVisionSystemQuestSetActivated QuestAsIVisionSystemQuestSetActivated()
	{
		return this.Quest<IVisionSystemQuestSetActivated>().Value;
	}

	public IVisionSystemQuestTargetLevel QuestAsIVisionSystemQuestTargetLevel()
	{
		return this.Quest<IVisionSystemQuestTargetLevel>().Value;
	}

	public static Offset<IVisionSystemQuestCondition> CreateIVisionSystemQuestCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), TVisionSystemQuest Quest_type = TVisionSystemQuest.NONE, int QuestOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddQuest(builder, QuestOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddQuestType(builder, Quest_type);
		AddType(builder, Type);
		return EndIVisionSystemQuestCondition(builder);
	}

	public static void StartIVisionSystemQuestCondition(FlatBufferBuilder builder)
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

	public static void AddQuestType(FlatBufferBuilder builder, TVisionSystemQuest questType)
	{
		builder.AddByte(2, (byte)questType, (byte)0);
	}

	public static void AddQuest(FlatBufferBuilder builder, int questOffset)
	{
		builder.AddOffset(3, questOffset, 0);
	}

	public static Offset<IVisionSystemQuestCondition> EndIVisionSystemQuestCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisionSystemQuestCondition>(builder.EndTable());
	}

	public IVisionSystemQuestConditionT UnPack()
	{
		IVisionSystemQuestConditionT visionSystemQuestConditionT = new IVisionSystemQuestConditionT();
		UnPackTo(visionSystemQuestConditionT);
		return visionSystemQuestConditionT;
	}

	public void UnPackTo(IVisionSystemQuestConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.Quest = new TVisionSystemQuestUnion();
		_o.Quest.Type = QuestType;
		switch (QuestType)
		{
		case TVisionSystemQuest.IVisionSystemQuestDoIdentify:
			_o.Quest.Value = (this.Quest<IVisionSystemQuestDoIdentify>().HasValue ? this.Quest<IVisionSystemQuestDoIdentify>().Value.UnPack() : null);
			break;
		case TVisionSystemQuest.IVisionSystemQuestSetActivated:
			_o.Quest.Value = (this.Quest<IVisionSystemQuestSetActivated>().HasValue ? this.Quest<IVisionSystemQuestSetActivated>().Value.UnPack() : null);
			break;
		case TVisionSystemQuest.IVisionSystemQuestTargetLevel:
			_o.Quest.Value = (this.Quest<IVisionSystemQuestTargetLevel>().HasValue ? this.Quest<IVisionSystemQuestTargetLevel>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IVisionSystemQuestCondition> Pack(FlatBufferBuilder builder, IVisionSystemQuestConditionT _o)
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
		TVisionSystemQuest quest_type = ((_o.Quest != null) ? _o.Quest.Type : TVisionSystemQuest.NONE);
		int questOffset = ((_o.Quest != null) ? TVisionSystemQuestUnion.Pack(builder, _o.Quest) : 0);
		return CreateIVisionSystemQuestCondition(builder, _o.Type, preConditionsOffset, quest_type, questOffset);
	}
}
