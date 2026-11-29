using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestStatisticsType_UnionUnion
{
	public IQuestStatisticsType_Union Type { get; set; }

	public object Value { get; set; }

	public IQuestStatisticsType_UnionUnion()
	{
		Type = IQuestStatisticsType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IQuestStatisticsTypeT AsIQuestStatisticsType()
	{
		return As<IQuestStatisticsTypeT>();
	}

	public static IQuestStatisticsType_UnionUnion FromIQuestStatisticsType(IQuestStatisticsTypeT _iqueststatisticstype)
	{
		return new IQuestStatisticsType_UnionUnion
		{
			Type = IQuestStatisticsType_Union.IQuestStatisticsType,
			Value = _iqueststatisticstype
		};
	}

	public IQuestStatisticsCollectT AsIQuestStatisticsCollect()
	{
		return As<IQuestStatisticsCollectT>();
	}

	public static IQuestStatisticsType_UnionUnion FromIQuestStatisticsCollect(IQuestStatisticsCollectT _iqueststatisticscollect)
	{
		return new IQuestStatisticsType_UnionUnion
		{
			Type = IQuestStatisticsType_Union.IQuestStatisticsCollect,
			Value = _iqueststatisticscollect
		};
	}

	public IQuestStatisticsUseSkillT AsIQuestStatisticsUseSkill()
	{
		return As<IQuestStatisticsUseSkillT>();
	}

	public static IQuestStatisticsType_UnionUnion FromIQuestStatisticsUseSkill(IQuestStatisticsUseSkillT _iqueststatisticsuseskill)
	{
		return new IQuestStatisticsType_UnionUnion
		{
			Type = IQuestStatisticsType_Union.IQuestStatisticsUseSkill,
			Value = _iqueststatisticsuseskill
		};
	}

	public IQuestStatisticsUseSkillNewT AsIQuestStatisticsUseSkillNew()
	{
		return As<IQuestStatisticsUseSkillNewT>();
	}

	public static IQuestStatisticsType_UnionUnion FromIQuestStatisticsUseSkillNew(IQuestStatisticsUseSkillNewT _iqueststatisticsuseskillnew)
	{
		return new IQuestStatisticsType_UnionUnion
		{
			Type = IQuestStatisticsType_Union.IQuestStatisticsUseSkillNew,
			Value = _iqueststatisticsuseskillnew
		};
	}

	public IQuestStatisticsPlayerTriggerMotionT AsIQuestStatisticsPlayerTriggerMotion()
	{
		return As<IQuestStatisticsPlayerTriggerMotionT>();
	}

	public static IQuestStatisticsType_UnionUnion FromIQuestStatisticsPlayerTriggerMotion(IQuestStatisticsPlayerTriggerMotionT _iqueststatisticsplayertriggermotion)
	{
		return new IQuestStatisticsType_UnionUnion
		{
			Type = IQuestStatisticsType_Union.IQuestStatisticsPlayerTriggerMotion,
			Value = _iqueststatisticsplayertriggermotion
		};
	}

	public IQuestStaticTimerT AsIQuestStaticTimer()
	{
		return As<IQuestStaticTimerT>();
	}

	public static IQuestStatisticsType_UnionUnion FromIQuestStaticTimer(IQuestStaticTimerT _iqueststatictimer)
	{
		return new IQuestStatisticsType_UnionUnion
		{
			Type = IQuestStatisticsType_Union.IQuestStaticTimer,
			Value = _iqueststatictimer
		};
	}

	public IQuestMonsterPointT AsIQuestMonsterPoint()
	{
		return As<IQuestMonsterPointT>();
	}

	public static IQuestStatisticsType_UnionUnion FromIQuestMonsterPoint(IQuestMonsterPointT _iquestmonsterpoint)
	{
		return new IQuestStatisticsType_UnionUnion
		{
			Type = IQuestStatisticsType_Union.IQuestMonsterPoint,
			Value = _iquestmonsterpoint
		};
	}

	public IQuestMonsterRemainingHealthT AsIQuestMonsterRemainingHealth()
	{
		return As<IQuestMonsterRemainingHealthT>();
	}

	public static IQuestStatisticsType_UnionUnion FromIQuestMonsterRemainingHealth(IQuestMonsterRemainingHealthT _iquestmonsterremaininghealth)
	{
		return new IQuestStatisticsType_UnionUnion
		{
			Type = IQuestStatisticsType_Union.IQuestMonsterRemainingHealth,
			Value = _iquestmonsterremaininghealth
		};
	}

	public IQuestMonsterHealthScoreT AsIQuestMonsterHealthScore()
	{
		return As<IQuestMonsterHealthScoreT>();
	}

	public static IQuestStatisticsType_UnionUnion FromIQuestMonsterHealthScore(IQuestMonsterHealthScoreT _iquestmonsterhealthscore)
	{
		return new IQuestStatisticsType_UnionUnion
		{
			Type = IQuestStatisticsType_Union.IQuestMonsterHealthScore,
			Value = _iquestmonsterhealthscore
		};
	}

	public IQuestPlayerHitStatisticsT AsIQuestPlayerHitStatistics()
	{
		return As<IQuestPlayerHitStatisticsT>();
	}

	public static IQuestStatisticsType_UnionUnion FromIQuestPlayerHitStatistics(IQuestPlayerHitStatisticsT _iquestplayerhitstatistics)
	{
		return new IQuestStatisticsType_UnionUnion
		{
			Type = IQuestStatisticsType_Union.IQuestPlayerHitStatistics,
			Value = _iquestplayerhitstatistics
		};
	}

	public IQuestMechaTrackScoreT AsIQuestMechaTrackScore()
	{
		return As<IQuestMechaTrackScoreT>();
	}

	public static IQuestStatisticsType_UnionUnion FromIQuestMechaTrackScore(IQuestMechaTrackScoreT _iquestmechatrackscore)
	{
		return new IQuestStatisticsType_UnionUnion
		{
			Type = IQuestStatisticsType_Union.IQuestMechaTrackScore,
			Value = _iquestmechatrackscore
		};
	}

	public static int Pack(FlatBufferBuilder builder, IQuestStatisticsType_UnionUnion _o)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IQuestStatisticsType_Union.IQuestStatisticsType => IQuestStatisticsType.Pack(builder, _o.AsIQuestStatisticsType()).Value, 
			IQuestStatisticsType_Union.IQuestStatisticsCollect => IQuestStatisticsCollect.Pack(builder, _o.AsIQuestStatisticsCollect()).Value, 
			IQuestStatisticsType_Union.IQuestStatisticsUseSkill => IQuestStatisticsUseSkill.Pack(builder, _o.AsIQuestStatisticsUseSkill()).Value, 
			IQuestStatisticsType_Union.IQuestStatisticsUseSkillNew => IQuestStatisticsUseSkillNew.Pack(builder, _o.AsIQuestStatisticsUseSkillNew()).Value, 
			IQuestStatisticsType_Union.IQuestStatisticsPlayerTriggerMotion => IQuestStatisticsPlayerTriggerMotion.Pack(builder, _o.AsIQuestStatisticsPlayerTriggerMotion()).Value, 
			IQuestStatisticsType_Union.IQuestStaticTimer => IQuestStaticTimer.Pack(builder, _o.AsIQuestStaticTimer()).Value, 
			IQuestStatisticsType_Union.IQuestMonsterPoint => IQuestMonsterPoint.Pack(builder, _o.AsIQuestMonsterPoint()).Value, 
			IQuestStatisticsType_Union.IQuestMonsterRemainingHealth => IQuestMonsterRemainingHealth.Pack(builder, _o.AsIQuestMonsterRemainingHealth()).Value, 
			IQuestStatisticsType_Union.IQuestMonsterHealthScore => IQuestMonsterHealthScore.Pack(builder, _o.AsIQuestMonsterHealthScore()).Value, 
			IQuestStatisticsType_Union.IQuestPlayerHitStatistics => IQuestPlayerHitStatistics.Pack(builder, _o.AsIQuestPlayerHitStatistics()).Value, 
			IQuestStatisticsType_Union.IQuestMechaTrackScore => IQuestMechaTrackScore.Pack(builder, _o.AsIQuestMechaTrackScore()).Value, 
			_ => 0, 
		};
	}
}
