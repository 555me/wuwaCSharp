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
}
