using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestScheduleMainTitle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TidTitle
	{
		get
		{
			int num = __p.__offset(4);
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
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TQuestSchedule.NONE;
			}
			return (TQuestSchedule)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CustomIcon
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

	public static IQuestScheduleMainTitle GetRootAsIQuestScheduleMainTitle(ByteBuffer _bb)
	{
		return GetRootAsIQuestScheduleMainTitle(_bb, default);
	}

	public static IQuestScheduleMainTitle GetRootAsIQuestScheduleMainTitle(ByteBuffer _bb, IQuestScheduleMainTitle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestScheduleMainTitle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidTitleBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTidTitleArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public TTable? QuestScheduleType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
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

	public static Offset<IQuestScheduleMainTitle> CreateIQuestScheduleMainTitle(FlatBufferBuilder builder, StringOffset TidTitleOffset = default(StringOffset), TQuestSchedule QuestScheduleType_type = TQuestSchedule.NONE, int QuestScheduleTypeOffset = 0, int CustomIcon = 0, byte NullMask = 0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddCustomIcon(builder, CustomIcon);
		AddQuestScheduleType(builder, QuestScheduleTypeOffset);
		AddTidTitle(builder, TidTitleOffset);
		AddNullMask(builder, NullMask);
		AddQuestScheduleTypeType(builder, QuestScheduleType_type);
		return EndIQuestScheduleMainTitle(builder);
	}

	public static void StartIQuestScheduleMainTitle(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddTidTitle(FlatBufferBuilder builder, StringOffset tidTitleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tidTitleOffset.Value, 0);
	}

	public static void AddQuestScheduleTypeType(FlatBufferBuilder builder, TQuestSchedule questScheduleTypeType)
	{
		builder.AddByte(1, (byte)questScheduleTypeType, (byte)0);
	}

	public static void AddQuestScheduleType(FlatBufferBuilder builder, int questScheduleTypeOffset)
	{
		builder.AddOffset(2, questScheduleTypeOffset, 0);
	}

	public static void AddCustomIcon(FlatBufferBuilder builder, int customIcon)
	{
		builder.AddInt(3, customIcon, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IQuestScheduleMainTitle> EndIQuestScheduleMainTitle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestScheduleMainTitle>(builder.EndTable());
	}

	public IQuestScheduleMainTitleT UnPack()
	{
		IQuestScheduleMainTitleT questScheduleMainTitleT = new IQuestScheduleMainTitleT();
		UnPackTo(questScheduleMainTitleT);
		return questScheduleMainTitleT;
	}

	public void UnPackTo(IQuestScheduleMainTitleT _o)
	{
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
		_o.CustomIcon = CustomIcon;
		_o.NullMask = NullMask;
	}

	public static Offset<IQuestScheduleMainTitle> Pack(FlatBufferBuilder builder, IQuestScheduleMainTitleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidTitleOffset = ((_o.TidTitle == null) ? default(StringOffset) : builder.CreateString(_o.TidTitle));
		TQuestSchedule questScheduleType_type = ((_o.QuestScheduleType != null) ? _o.QuestScheduleType.Type : TQuestSchedule.NONE);
		int questScheduleTypeOffset = ((_o.QuestScheduleType != null) ? TQuestScheduleUnion.Pack(builder, _o.QuestScheduleType) : 0);
		return CreateIQuestScheduleMainTitle(builder, tidTitleOffset, questScheduleType_type, questScheduleTypeOffset, _o.CustomIcon, _o.NullMask);
	}
}
