using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TQuestStatisticsUnion
{
	public TQuestStatistics Type { get; set; }

	public object Value { get; set; }

	public TQuestStatisticsUnion()
	{
		Type = TQuestStatistics.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IQuestMechaTrackScoreT AsIQuestMechaTrackScore()
	{
		return As<IQuestMechaTrackScoreT>();
	}

	public static TQuestStatisticsUnion FromIQuestMechaTrackScore(IQuestMechaTrackScoreT _iquestmechatrackscore)
	{
		return new TQuestStatisticsUnion
		{
			Type = TQuestStatistics.IQuestMechaTrackScore,
			Value = _iquestmechatrackscore
		};
	}

	public IQuestMonsterHealthScoreT AsIQuestMonsterHealthScore()
	{
		return As<IQuestMonsterHealthScoreT>();
	}

	public static TQuestStatisticsUnion FromIQuestMonsterHealthScore(IQuestMonsterHealthScoreT _iquestmonsterhealthscore)
	{
		return new TQuestStatisticsUnion
		{
			Type = TQuestStatistics.IQuestMonsterHealthScore,
			Value = _iquestmonsterhealthscore
		};
	}

	public IQuestMonsterPointT AsIQuestMonsterPoint()
	{
		return As<IQuestMonsterPointT>();
	}

	public static TQuestStatisticsUnion FromIQuestMonsterPoint(IQuestMonsterPointT _iquestmonsterpoint)
	{
		return new TQuestStatisticsUnion
		{
			Type = TQuestStatistics.IQuestMonsterPoint,
			Value = _iquestmonsterpoint
		};
	}

	public IQuestMonsterRemainingHealthT AsIQuestMonsterRemainingHealth()
	{
		return As<IQuestMonsterRemainingHealthT>();
	}

	public static TQuestStatisticsUnion FromIQuestMonsterRemainingHealth(IQuestMonsterRemainingHealthT _iquestmonsterremaininghealth)
	{
		return new TQuestStatisticsUnion
		{
			Type = TQuestStatistics.IQuestMonsterRemainingHealth,
			Value = _iquestmonsterremaininghealth
		};
	}

	public IQuestPlayerHitStatisticsT AsIQuestPlayerHitStatistics()
	{
		return As<IQuestPlayerHitStatisticsT>();
	}

	public static TQuestStatisticsUnion FromIQuestPlayerHitStatistics(IQuestPlayerHitStatisticsT _iquestplayerhitstatistics)
	{
		return new TQuestStatisticsUnion
		{
			Type = TQuestStatistics.IQuestPlayerHitStatistics,
			Value = _iquestplayerhitstatistics
		};
	}

	public IQuestStaticTimerT AsIQuestStaticTimer()
	{
		return As<IQuestStaticTimerT>();
	}

	public static TQuestStatisticsUnion FromIQuestStaticTimer(IQuestStaticTimerT _iqueststatictimer)
	{
		return new TQuestStatisticsUnion
		{
			Type = TQuestStatistics.IQuestStaticTimer,
			Value = _iqueststatictimer
		};
	}

	public IQuestStatisticsCollectT AsIQuestStatisticsCollect()
	{
		return As<IQuestStatisticsCollectT>();
	}

	public static TQuestStatisticsUnion FromIQuestStatisticsCollect(IQuestStatisticsCollectT _iqueststatisticscollect)
	{
		return new TQuestStatisticsUnion
		{
			Type = TQuestStatistics.IQuestStatisticsCollect,
			Value = _iqueststatisticscollect
		};
	}

	public IQuestStatisticsPlayerTriggerMotionT AsIQuestStatisticsPlayerTriggerMotion()
	{
		return As<IQuestStatisticsPlayerTriggerMotionT>();
	}

	public static TQuestStatisticsUnion FromIQuestStatisticsPlayerTriggerMotion(IQuestStatisticsPlayerTriggerMotionT _iqueststatisticsplayertriggermotion)
	{
		return new TQuestStatisticsUnion
		{
			Type = TQuestStatistics.IQuestStatisticsPlayerTriggerMotion,
			Value = _iqueststatisticsplayertriggermotion
		};
	}

	public IQuestStatisticsUseSkillT AsIQuestStatisticsUseSkill()
	{
		return As<IQuestStatisticsUseSkillT>();
	}

	public static TQuestStatisticsUnion FromIQuestStatisticsUseSkill(IQuestStatisticsUseSkillT _iqueststatisticsuseskill)
	{
		return new TQuestStatisticsUnion
		{
			Type = TQuestStatistics.IQuestStatisticsUseSkill,
			Value = _iqueststatisticsuseskill
		};
	}

	public IQuestStatisticsUseSkillNewT AsIQuestStatisticsUseSkillNew()
	{
		return As<IQuestStatisticsUseSkillNewT>();
	}

	public static TQuestStatisticsUnion FromIQuestStatisticsUseSkillNew(IQuestStatisticsUseSkillNewT _iqueststatisticsuseskillnew)
	{
		return new TQuestStatisticsUnion
		{
			Type = TQuestStatistics.IQuestStatisticsUseSkillNew,
			Value = _iqueststatisticsuseskillnew
		};
	}

	public static int Pack(FlatBufferBuilder builder, TQuestStatisticsUnion _o)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TQuestStatistics.IQuestMechaTrackScore => IQuestMechaTrackScore.Pack(builder, _o.AsIQuestMechaTrackScore()).Value, 
			TQuestStatistics.IQuestMonsterHealthScore => IQuestMonsterHealthScore.Pack(builder, _o.AsIQuestMonsterHealthScore()).Value, 
			TQuestStatistics.IQuestMonsterPoint => IQuestMonsterPoint.Pack(builder, _o.AsIQuestMonsterPoint()).Value, 
			TQuestStatistics.IQuestMonsterRemainingHealth => IQuestMonsterRemainingHealth.Pack(builder, _o.AsIQuestMonsterRemainingHealth()).Value, 
			TQuestStatistics.IQuestPlayerHitStatistics => IQuestPlayerHitStatistics.Pack(builder, _o.AsIQuestPlayerHitStatistics()).Value, 
			TQuestStatistics.IQuestStaticTimer => IQuestStaticTimer.Pack(builder, _o.AsIQuestStaticTimer()).Value, 
			TQuestStatistics.IQuestStatisticsCollect => IQuestStatisticsCollect.Pack(builder, _o.AsIQuestStatisticsCollect()).Value, 
			TQuestStatistics.IQuestStatisticsPlayerTriggerMotion => IQuestStatisticsPlayerTriggerMotion.Pack(builder, _o.AsIQuestStatisticsPlayerTriggerMotion()).Value, 
			TQuestStatistics.IQuestStatisticsUseSkill => IQuestStatisticsUseSkill.Pack(builder, _o.AsIQuestStatisticsUseSkill()).Value, 
			TQuestStatistics.IQuestStatisticsUseSkillNew => IQuestStatisticsUseSkillNew.Pack(builder, _o.AsIQuestStatisticsUseSkillNew()).Value, 
			_ => 0, 
		};
	}
}
