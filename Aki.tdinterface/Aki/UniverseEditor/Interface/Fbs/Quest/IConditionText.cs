using System;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IConditionText : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string TidTitle
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TQuestSchedule QuestScheduleTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TQuestSchedule.NONE;
			}
			return (TQuestSchedule)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IProgressBar? ProgressBar
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IProgressBar).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConditionText GetRootAsIConditionText(ByteBuffer _bb)
	{
		return GetRootAsIConditionText(_bb, default);
	}

	public static IConditionText GetRootAsIConditionText(ByteBuffer _bb, IConditionText obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConditionText __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidTitleBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidTitleArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TTable? QuestScheduleType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IQuestScheduleBtTreeVar QuestScheduleTypeAsIQuestScheduleBtTreeVar()
	{
		return this.QuestScheduleType<IQuestScheduleBtTreeVar>().Value;
	}

	public IQuestScheduleChildQuestCompleted QuestScheduleTypeAsIQuestScheduleChildQuestCompleted()
	{
		return this.QuestScheduleType<IQuestScheduleChildQuestCompleted>().Value;
	}

	public IQuestScheduleChildQuestCompletedCount QuestScheduleTypeAsIQuestScheduleChildQuestCompletedCount()
	{
		return this.QuestScheduleType<IQuestScheduleChildQuestCompletedCount>().Value;
	}

	public IQuestScheduleDistanceValue QuestScheduleTypeAsIQuestScheduleDistanceValue()
	{
		return this.QuestScheduleType<IQuestScheduleDistanceValue>().Value;
	}

	public IQuestScheduleEntityHP QuestScheduleTypeAsIQuestScheduleEntityHP()
	{
		return this.QuestScheduleType<IQuestScheduleEntityHP>().Value;
	}

	public IQuestScheduleMeetCondition QuestScheduleTypeAsIQuestScheduleMeetCondition()
	{
		return this.QuestScheduleType<IQuestScheduleMeetCondition>().Value;
	}

	public IQuestScheduleMultiBtTreeVar QuestScheduleTypeAsIQuestScheduleMultiBtTreeVar()
	{
		return this.QuestScheduleType<IQuestScheduleMultiBtTreeVar>().Value;
	}

	public IQuestScheduleNone QuestScheduleTypeAsIQuestScheduleNone()
	{
		return this.QuestScheduleType<IQuestScheduleNone>().Value;
	}

	public IQuestScheduleProgressValue QuestScheduleTypeAsIQuestScheduleProgressValue()
	{
		return this.QuestScheduleType<IQuestScheduleProgressValue>().Value;
	}

	public IQuestScheduleRoleTowerChallengeTitle QuestScheduleTypeAsIQuestScheduleRoleTowerChallengeTitle()
	{
		return this.QuestScheduleType<IQuestScheduleRoleTowerChallengeTitle>().Value;
	}

	public IQuestScheduleScore QuestScheduleTypeAsIQuestScheduleScore()
	{
		return this.QuestScheduleType<IQuestScheduleScore>().Value;
	}

	public IQuestScheduleTimeLeft QuestScheduleTypeAsIQuestScheduleTimeLeft()
	{
		return this.QuestScheduleType<IQuestScheduleTimeLeft>().Value;
	}

	public IQuestScheduleTowerChallengeTitle QuestScheduleTypeAsIQuestScheduleTowerChallengeTitle()
	{
		return this.QuestScheduleType<IQuestScheduleTowerChallengeTitle>().Value;
	}

	public static Offset<IConditionText> CreateIConditionText(FlatBufferBuilder builder, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), StringOffset TidTitleOffset = default(StringOffset), TQuestSchedule QuestScheduleType_type = TQuestSchedule.NONE, int QuestScheduleTypeOffset = 0, Offset<IProgressBar> ProgressBarOffset = default(Offset<IProgressBar>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddProgressBar(builder, ProgressBarOffset);
		AddQuestScheduleType(builder, QuestScheduleTypeOffset);
		AddTidTitle(builder, TidTitleOffset);
		AddCondition(builder, ConditionOffset);
		AddQuestScheduleTypeType(builder, QuestScheduleType_type);
		return EndIConditionText(builder);
	}

	public static void StartIConditionText(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, conditionOffset.Value, 0);
	}

	public static void AddTidTitle(FlatBufferBuilder builder, StringOffset tidTitleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidTitleOffset.Value, 0);
	}

	public static void AddQuestScheduleTypeType(FlatBufferBuilder builder, TQuestSchedule questScheduleTypeType)
	{
		builder.AddByte(2, (byte)questScheduleTypeType, (byte)0);
	}

	public static void AddQuestScheduleType(FlatBufferBuilder builder, int questScheduleTypeOffset)
	{
		builder.AddOffset(3, questScheduleTypeOffset, 0);
	}

	public static void AddProgressBar(FlatBufferBuilder builder, Offset<IProgressBar> progressBarOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, progressBarOffset.Value, 0);
	}

	public static Offset<IConditionText> EndIConditionText(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConditionText>(builder.EndTable());
	}

	public IConditionTextT UnPack()
	{
		IConditionTextT conditionTextT = new IConditionTextT();
		UnPackTo(conditionTextT);
		return conditionTextT;
	}

	public void UnPackTo(IConditionTextT _o)
	{
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.TidTitle = TidTitle;
		_o.QuestScheduleType = new TQuestScheduleUnion();
		_o.QuestScheduleType.Type = QuestScheduleTypeType;
		switch (QuestScheduleTypeType)
		{
		case TQuestSchedule.IQuestScheduleBtTreeVar:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleBtTreeVar>().HasValue ? this.QuestScheduleType<IQuestScheduleBtTreeVar>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleChildQuestCompleted:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleChildQuestCompleted>().HasValue ? this.QuestScheduleType<IQuestScheduleChildQuestCompleted>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleChildQuestCompletedCount:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleChildQuestCompletedCount>().HasValue ? this.QuestScheduleType<IQuestScheduleChildQuestCompletedCount>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleDistanceValue:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleDistanceValue>().HasValue ? this.QuestScheduleType<IQuestScheduleDistanceValue>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleEntityHP:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleEntityHP>().HasValue ? this.QuestScheduleType<IQuestScheduleEntityHP>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleMeetCondition:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleMeetCondition>().HasValue ? this.QuestScheduleType<IQuestScheduleMeetCondition>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleMultiBtTreeVar:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleMultiBtTreeVar>().HasValue ? this.QuestScheduleType<IQuestScheduleMultiBtTreeVar>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleNone:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleNone>().HasValue ? this.QuestScheduleType<IQuestScheduleNone>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleProgressValue:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleProgressValue>().HasValue ? this.QuestScheduleType<IQuestScheduleProgressValue>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleRoleTowerChallengeTitle:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleRoleTowerChallengeTitle>().HasValue ? this.QuestScheduleType<IQuestScheduleRoleTowerChallengeTitle>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleScore:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleScore>().HasValue ? this.QuestScheduleType<IQuestScheduleScore>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleTimeLeft:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleTimeLeft>().HasValue ? this.QuestScheduleType<IQuestScheduleTimeLeft>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleTowerChallengeTitle:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleTowerChallengeTitle>().HasValue ? this.QuestScheduleType<IQuestScheduleTowerChallengeTitle>().Value.UnPack() : null);
			break;
		}
		_o.ProgressBar = (ProgressBar.HasValue ? ProgressBar.Value.UnPack() : null);
	}

	public static Offset<IConditionText> Pack(FlatBufferBuilder builder, IConditionTextT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		StringOffset tidTitleOffset = ((_o.TidTitle == null) ? default(StringOffset) : builder.CreateString(_o.TidTitle));
		TQuestSchedule questScheduleType_type = ((_o.QuestScheduleType != null) ? _o.QuestScheduleType.Type : TQuestSchedule.NONE);
		int questScheduleTypeOffset = ((_o.QuestScheduleType != null) ? TQuestScheduleUnion.Pack(builder, _o.QuestScheduleType) : 0);
		Offset<IProgressBar> progressBarOffset = ((_o.ProgressBar == null) ? default(Offset<IProgressBar>) : IProgressBar.Pack(builder, _o.ProgressBar));
		return CreateIConditionText(builder, conditionOffset, tidTitleOffset, questScheduleType_type, questScheduleTypeOffset, progressBarOffset);
	}
}
