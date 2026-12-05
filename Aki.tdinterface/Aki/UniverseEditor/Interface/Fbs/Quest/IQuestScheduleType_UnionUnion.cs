using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestScheduleType_UnionUnion
{
	public IQuestScheduleType_Union Type { get; set; }

	public object Value { get; set; }

	public IQuestScheduleType_UnionUnion()
	{
		Type = IQuestScheduleType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IQuestScheduleTypeT AsIQuestScheduleType()
	{
		return As<IQuestScheduleTypeT>();
	}

	public static IQuestScheduleType_UnionUnion FromIQuestScheduleType(IQuestScheduleTypeT _iquestscheduletype)
	{
		return new IQuestScheduleType_UnionUnion
		{
			Type = IQuestScheduleType_Union.IQuestScheduleType,
			Value = _iquestscheduletype
		};
	}

	public IQuestScheduleNoneT AsIQuestScheduleNone()
	{
		return As<IQuestScheduleNoneT>();
	}

	public static IQuestScheduleType_UnionUnion FromIQuestScheduleNone(IQuestScheduleNoneT _iquestschedulenone)
	{
		return new IQuestScheduleType_UnionUnion
		{
			Type = IQuestScheduleType_Union.IQuestScheduleNone,
			Value = _iquestschedulenone
		};
	}

	public IQuestScheduleEntityHPT AsIQuestScheduleEntityHP()
	{
		return As<IQuestScheduleEntityHPT>();
	}

	public static IQuestScheduleType_UnionUnion FromIQuestScheduleEntityHP(IQuestScheduleEntityHPT _iquestscheduleentityhp)
	{
		return new IQuestScheduleType_UnionUnion
		{
			Type = IQuestScheduleType_Union.IQuestScheduleEntityHP,
			Value = _iquestscheduleentityhp
		};
	}

	public IQuestScheduleScoreT AsIQuestScheduleScore()
	{
		return As<IQuestScheduleScoreT>();
	}

	public static IQuestScheduleType_UnionUnion FromIQuestScheduleScore(IQuestScheduleScoreT _iquestschedulescore)
	{
		return new IQuestScheduleType_UnionUnion
		{
			Type = IQuestScheduleType_Union.IQuestScheduleScore,
			Value = _iquestschedulescore
		};
	}

	public IQuestScheduleChildQuestCompletedT AsIQuestScheduleChildQuestCompleted()
	{
		return As<IQuestScheduleChildQuestCompletedT>();
	}

	public static IQuestScheduleType_UnionUnion FromIQuestScheduleChildQuestCompleted(IQuestScheduleChildQuestCompletedT _iquestschedulechildquestcompleted)
	{
		return new IQuestScheduleType_UnionUnion
		{
			Type = IQuestScheduleType_Union.IQuestScheduleChildQuestCompleted,
			Value = _iquestschedulechildquestcompleted
		};
	}

	public IQuestScheduleChildQuestCompletedCountT AsIQuestScheduleChildQuestCompletedCount()
	{
		return As<IQuestScheduleChildQuestCompletedCountT>();
	}

	public static IQuestScheduleType_UnionUnion FromIQuestScheduleChildQuestCompletedCount(IQuestScheduleChildQuestCompletedCountT _iquestschedulechildquestcompletedcount)
	{
		return new IQuestScheduleType_UnionUnion
		{
			Type = IQuestScheduleType_Union.IQuestScheduleChildQuestCompletedCount,
			Value = _iquestschedulechildquestcompletedcount
		};
	}

	public IQuestScheduleTowerChallengeTitleT AsIQuestScheduleTowerChallengeTitle()
	{
		return As<IQuestScheduleTowerChallengeTitleT>();
	}

	public static IQuestScheduleType_UnionUnion FromIQuestScheduleTowerChallengeTitle(IQuestScheduleTowerChallengeTitleT _iquestscheduletowerchallengetitle)
	{
		return new IQuestScheduleType_UnionUnion
		{
			Type = IQuestScheduleType_Union.IQuestScheduleTowerChallengeTitle,
			Value = _iquestscheduletowerchallengetitle
		};
	}

	public IQuestScheduleRoleTowerChallengeTitleT AsIQuestScheduleRoleTowerChallengeTitle()
	{
		return As<IQuestScheduleRoleTowerChallengeTitleT>();
	}

	public static IQuestScheduleType_UnionUnion FromIQuestScheduleRoleTowerChallengeTitle(IQuestScheduleRoleTowerChallengeTitleT _iquestscheduleroletowerchallengetitle)
	{
		return new IQuestScheduleType_UnionUnion
		{
			Type = IQuestScheduleType_Union.IQuestScheduleRoleTowerChallengeTitle,
			Value = _iquestscheduleroletowerchallengetitle
		};
	}

	public IQuestScheduleBtTreeVarT AsIQuestScheduleBtTreeVar()
	{
		return As<IQuestScheduleBtTreeVarT>();
	}

	public static IQuestScheduleType_UnionUnion FromIQuestScheduleBtTreeVar(IQuestScheduleBtTreeVarT _iquestschedulebttreevar)
	{
		return new IQuestScheduleType_UnionUnion
		{
			Type = IQuestScheduleType_Union.IQuestScheduleBtTreeVar,
			Value = _iquestschedulebttreevar
		};
	}

	public IQuestScheduleMultiBtTreeVarT AsIQuestScheduleMultiBtTreeVar()
	{
		return As<IQuestScheduleMultiBtTreeVarT>();
	}

	public static IQuestScheduleType_UnionUnion FromIQuestScheduleMultiBtTreeVar(IQuestScheduleMultiBtTreeVarT _iquestschedulemultibttreevar)
	{
		return new IQuestScheduleType_UnionUnion
		{
			Type = IQuestScheduleType_Union.IQuestScheduleMultiBtTreeVar,
			Value = _iquestschedulemultibttreevar
		};
	}

	public IQuestScheduleTimeLeftT AsIQuestScheduleTimeLeft()
	{
		return As<IQuestScheduleTimeLeftT>();
	}

	public static IQuestScheduleType_UnionUnion FromIQuestScheduleTimeLeft(IQuestScheduleTimeLeftT _iquestscheduletimeleft)
	{
		return new IQuestScheduleType_UnionUnion
		{
			Type = IQuestScheduleType_Union.IQuestScheduleTimeLeft,
			Value = _iquestscheduletimeleft
		};
	}

	public IQuestScheduleMeetConditionT AsIQuestScheduleMeetCondition()
	{
		return As<IQuestScheduleMeetConditionT>();
	}

	public static IQuestScheduleType_UnionUnion FromIQuestScheduleMeetCondition(IQuestScheduleMeetConditionT _iquestschedulemeetcondition)
	{
		return new IQuestScheduleType_UnionUnion
		{
			Type = IQuestScheduleType_Union.IQuestScheduleMeetCondition,
			Value = _iquestschedulemeetcondition
		};
	}

	public IQuestScheduleProgressValueT AsIQuestScheduleProgressValue()
	{
		return As<IQuestScheduleProgressValueT>();
	}

	public static IQuestScheduleType_UnionUnion FromIQuestScheduleProgressValue(IQuestScheduleProgressValueT _iquestscheduleprogressvalue)
	{
		return new IQuestScheduleType_UnionUnion
		{
			Type = IQuestScheduleType_Union.IQuestScheduleProgressValue,
			Value = _iquestscheduleprogressvalue
		};
	}

	public IQuestScheduleDistanceValueT AsIQuestScheduleDistanceValue()
	{
		return As<IQuestScheduleDistanceValueT>();
	}

	public static IQuestScheduleType_UnionUnion FromIQuestScheduleDistanceValue(IQuestScheduleDistanceValueT _iquestscheduledistancevalue)
	{
		return new IQuestScheduleType_UnionUnion
		{
			Type = IQuestScheduleType_Union.IQuestScheduleDistanceValue,
			Value = _iquestscheduledistancevalue
		};
	}

	public static int Pack(FlatBufferBuilder builder, IQuestScheduleType_UnionUnion _o)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IQuestScheduleType_Union.IQuestScheduleType => IQuestScheduleType.Pack(builder, _o.AsIQuestScheduleType()).Value, 
			IQuestScheduleType_Union.IQuestScheduleNone => IQuestScheduleNone.Pack(builder, _o.AsIQuestScheduleNone()).Value, 
			IQuestScheduleType_Union.IQuestScheduleEntityHP => IQuestScheduleEntityHP.Pack(builder, _o.AsIQuestScheduleEntityHP()).Value, 
			IQuestScheduleType_Union.IQuestScheduleScore => IQuestScheduleScore.Pack(builder, _o.AsIQuestScheduleScore()).Value, 
			IQuestScheduleType_Union.IQuestScheduleChildQuestCompleted => IQuestScheduleChildQuestCompleted.Pack(builder, _o.AsIQuestScheduleChildQuestCompleted()).Value, 
			IQuestScheduleType_Union.IQuestScheduleChildQuestCompletedCount => IQuestScheduleChildQuestCompletedCount.Pack(builder, _o.AsIQuestScheduleChildQuestCompletedCount()).Value, 
			IQuestScheduleType_Union.IQuestScheduleTowerChallengeTitle => IQuestScheduleTowerChallengeTitle.Pack(builder, _o.AsIQuestScheduleTowerChallengeTitle()).Value, 
			IQuestScheduleType_Union.IQuestScheduleRoleTowerChallengeTitle => IQuestScheduleRoleTowerChallengeTitle.Pack(builder, _o.AsIQuestScheduleRoleTowerChallengeTitle()).Value, 
			IQuestScheduleType_Union.IQuestScheduleBtTreeVar => IQuestScheduleBtTreeVar.Pack(builder, _o.AsIQuestScheduleBtTreeVar()).Value, 
			IQuestScheduleType_Union.IQuestScheduleMultiBtTreeVar => IQuestScheduleMultiBtTreeVar.Pack(builder, _o.AsIQuestScheduleMultiBtTreeVar()).Value, 
			IQuestScheduleType_Union.IQuestScheduleTimeLeft => IQuestScheduleTimeLeft.Pack(builder, _o.AsIQuestScheduleTimeLeft()).Value, 
			IQuestScheduleType_Union.IQuestScheduleMeetCondition => IQuestScheduleMeetCondition.Pack(builder, _o.AsIQuestScheduleMeetCondition()).Value, 
			IQuestScheduleType_Union.IQuestScheduleProgressValue => IQuestScheduleProgressValue.Pack(builder, _o.AsIQuestScheduleProgressValue()).Value, 
			IQuestScheduleType_Union.IQuestScheduleDistanceValue => IQuestScheduleDistanceValue.Pack(builder, _o.AsIQuestScheduleDistanceValue()).Value, 
			_ => 0, 
		};
	}
}
