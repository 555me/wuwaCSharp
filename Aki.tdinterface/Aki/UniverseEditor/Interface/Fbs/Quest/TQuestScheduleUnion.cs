using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TQuestScheduleUnion
{
	public TQuestSchedule Type { get; set; }

	public object Value { get; set; }

	public TQuestScheduleUnion()
	{
		Type = TQuestSchedule.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IQuestScheduleBtTreeVarT AsIQuestScheduleBtTreeVar()
	{
		return As<IQuestScheduleBtTreeVarT>();
	}

	public static TQuestScheduleUnion FromIQuestScheduleBtTreeVar(IQuestScheduleBtTreeVarT _iquestschedulebttreevar)
	{
		return new TQuestScheduleUnion
		{
			Type = TQuestSchedule.IQuestScheduleBtTreeVar,
			Value = _iquestschedulebttreevar
		};
	}

	public IQuestScheduleChildQuestCompletedT AsIQuestScheduleChildQuestCompleted()
	{
		return As<IQuestScheduleChildQuestCompletedT>();
	}

	public static TQuestScheduleUnion FromIQuestScheduleChildQuestCompleted(IQuestScheduleChildQuestCompletedT _iquestschedulechildquestcompleted)
	{
		return new TQuestScheduleUnion
		{
			Type = TQuestSchedule.IQuestScheduleChildQuestCompleted,
			Value = _iquestschedulechildquestcompleted
		};
	}

	public IQuestScheduleChildQuestCompletedCountT AsIQuestScheduleChildQuestCompletedCount()
	{
		return As<IQuestScheduleChildQuestCompletedCountT>();
	}

	public static TQuestScheduleUnion FromIQuestScheduleChildQuestCompletedCount(IQuestScheduleChildQuestCompletedCountT _iquestschedulechildquestcompletedcount)
	{
		return new TQuestScheduleUnion
		{
			Type = TQuestSchedule.IQuestScheduleChildQuestCompletedCount,
			Value = _iquestschedulechildquestcompletedcount
		};
	}

	public IQuestScheduleDistanceValueT AsIQuestScheduleDistanceValue()
	{
		return As<IQuestScheduleDistanceValueT>();
	}

	public static TQuestScheduleUnion FromIQuestScheduleDistanceValue(IQuestScheduleDistanceValueT _iquestscheduledistancevalue)
	{
		return new TQuestScheduleUnion
		{
			Type = TQuestSchedule.IQuestScheduleDistanceValue,
			Value = _iquestscheduledistancevalue
		};
	}

	public IQuestScheduleEntityHPT AsIQuestScheduleEntityHP()
	{
		return As<IQuestScheduleEntityHPT>();
	}

	public static TQuestScheduleUnion FromIQuestScheduleEntityHP(IQuestScheduleEntityHPT _iquestscheduleentityhp)
	{
		return new TQuestScheduleUnion
		{
			Type = TQuestSchedule.IQuestScheduleEntityHP,
			Value = _iquestscheduleentityhp
		};
	}

	public IQuestScheduleMeetConditionT AsIQuestScheduleMeetCondition()
	{
		return As<IQuestScheduleMeetConditionT>();
	}

	public static TQuestScheduleUnion FromIQuestScheduleMeetCondition(IQuestScheduleMeetConditionT _iquestschedulemeetcondition)
	{
		return new TQuestScheduleUnion
		{
			Type = TQuestSchedule.IQuestScheduleMeetCondition,
			Value = _iquestschedulemeetcondition
		};
	}

	public IQuestScheduleMultiBtTreeVarT AsIQuestScheduleMultiBtTreeVar()
	{
		return As<IQuestScheduleMultiBtTreeVarT>();
	}

	public static TQuestScheduleUnion FromIQuestScheduleMultiBtTreeVar(IQuestScheduleMultiBtTreeVarT _iquestschedulemultibttreevar)
	{
		return new TQuestScheduleUnion
		{
			Type = TQuestSchedule.IQuestScheduleMultiBtTreeVar,
			Value = _iquestschedulemultibttreevar
		};
	}

	public IQuestScheduleNoneT AsIQuestScheduleNone()
	{
		return As<IQuestScheduleNoneT>();
	}

	public static TQuestScheduleUnion FromIQuestScheduleNone(IQuestScheduleNoneT _iquestschedulenone)
	{
		return new TQuestScheduleUnion
		{
			Type = TQuestSchedule.IQuestScheduleNone,
			Value = _iquestschedulenone
		};
	}

	public IQuestScheduleProgressValueT AsIQuestScheduleProgressValue()
	{
		return As<IQuestScheduleProgressValueT>();
	}

	public static TQuestScheduleUnion FromIQuestScheduleProgressValue(IQuestScheduleProgressValueT _iquestscheduleprogressvalue)
	{
		return new TQuestScheduleUnion
		{
			Type = TQuestSchedule.IQuestScheduleProgressValue,
			Value = _iquestscheduleprogressvalue
		};
	}

	public IQuestScheduleRoleTowerChallengeTitleT AsIQuestScheduleRoleTowerChallengeTitle()
	{
		return As<IQuestScheduleRoleTowerChallengeTitleT>();
	}

	public static TQuestScheduleUnion FromIQuestScheduleRoleTowerChallengeTitle(IQuestScheduleRoleTowerChallengeTitleT _iquestscheduleroletowerchallengetitle)
	{
		return new TQuestScheduleUnion
		{
			Type = TQuestSchedule.IQuestScheduleRoleTowerChallengeTitle,
			Value = _iquestscheduleroletowerchallengetitle
		};
	}

	public IQuestScheduleScoreT AsIQuestScheduleScore()
	{
		return As<IQuestScheduleScoreT>();
	}

	public static TQuestScheduleUnion FromIQuestScheduleScore(IQuestScheduleScoreT _iquestschedulescore)
	{
		return new TQuestScheduleUnion
		{
			Type = TQuestSchedule.IQuestScheduleScore,
			Value = _iquestschedulescore
		};
	}

	public IQuestScheduleTimeLeftT AsIQuestScheduleTimeLeft()
	{
		return As<IQuestScheduleTimeLeftT>();
	}

	public static TQuestScheduleUnion FromIQuestScheduleTimeLeft(IQuestScheduleTimeLeftT _iquestscheduletimeleft)
	{
		return new TQuestScheduleUnion
		{
			Type = TQuestSchedule.IQuestScheduleTimeLeft,
			Value = _iquestscheduletimeleft
		};
	}

	public IQuestScheduleTowerChallengeTitleT AsIQuestScheduleTowerChallengeTitle()
	{
		return As<IQuestScheduleTowerChallengeTitleT>();
	}

	public static TQuestScheduleUnion FromIQuestScheduleTowerChallengeTitle(IQuestScheduleTowerChallengeTitleT _iquestscheduletowerchallengetitle)
	{
		return new TQuestScheduleUnion
		{
			Type = TQuestSchedule.IQuestScheduleTowerChallengeTitle,
			Value = _iquestscheduletowerchallengetitle
		};
	}

	public static int Pack(FlatBufferBuilder builder, TQuestScheduleUnion _o)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TQuestSchedule.IQuestScheduleBtTreeVar => IQuestScheduleBtTreeVar.Pack(builder, _o.AsIQuestScheduleBtTreeVar()).Value, 
			TQuestSchedule.IQuestScheduleChildQuestCompleted => IQuestScheduleChildQuestCompleted.Pack(builder, _o.AsIQuestScheduleChildQuestCompleted()).Value, 
			TQuestSchedule.IQuestScheduleChildQuestCompletedCount => IQuestScheduleChildQuestCompletedCount.Pack(builder, _o.AsIQuestScheduleChildQuestCompletedCount()).Value, 
			TQuestSchedule.IQuestScheduleDistanceValue => IQuestScheduleDistanceValue.Pack(builder, _o.AsIQuestScheduleDistanceValue()).Value, 
			TQuestSchedule.IQuestScheduleEntityHP => IQuestScheduleEntityHP.Pack(builder, _o.AsIQuestScheduleEntityHP()).Value, 
			TQuestSchedule.IQuestScheduleMeetCondition => IQuestScheduleMeetCondition.Pack(builder, _o.AsIQuestScheduleMeetCondition()).Value, 
			TQuestSchedule.IQuestScheduleMultiBtTreeVar => IQuestScheduleMultiBtTreeVar.Pack(builder, _o.AsIQuestScheduleMultiBtTreeVar()).Value, 
			TQuestSchedule.IQuestScheduleNone => IQuestScheduleNone.Pack(builder, _o.AsIQuestScheduleNone()).Value, 
			TQuestSchedule.IQuestScheduleProgressValue => IQuestScheduleProgressValue.Pack(builder, _o.AsIQuestScheduleProgressValue()).Value, 
			TQuestSchedule.IQuestScheduleRoleTowerChallengeTitle => IQuestScheduleRoleTowerChallengeTitle.Pack(builder, _o.AsIQuestScheduleRoleTowerChallengeTitle()).Value, 
			TQuestSchedule.IQuestScheduleScore => IQuestScheduleScore.Pack(builder, _o.AsIQuestScheduleScore()).Value, 
			TQuestSchedule.IQuestScheduleTimeLeft => IQuestScheduleTimeLeft.Pack(builder, _o.AsIQuestScheduleTimeLeft()).Value, 
			TQuestSchedule.IQuestScheduleTowerChallengeTitle => IQuestScheduleTowerChallengeTitle.Pack(builder, _o.AsIQuestScheduleTowerChallengeTitle()).Value, 
			_ => 0, 
		};
	}
}
