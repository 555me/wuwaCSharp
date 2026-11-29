using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TQuestPlayerHitStatisticsUnion
{
	public TQuestPlayerHitStatistics Type { get; set; }

	public object Value { get; set; }

	public TQuestPlayerHitStatisticsUnion()
	{
		Type = TQuestPlayerHitStatistics.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IQuestPlayerBeDamageT AsIQuestPlayerBeDamage()
	{
		return As<IQuestPlayerBeDamageT>();
	}

	public static TQuestPlayerHitStatisticsUnion FromIQuestPlayerBeDamage(IQuestPlayerBeDamageT _iquestplayerbedamage)
	{
		return new TQuestPlayerHitStatisticsUnion
		{
			Type = TQuestPlayerHitStatistics.IQuestPlayerBeDamage,
			Value = _iquestplayerbedamage
		};
	}

	public IQuestPlayerHitCountT AsIQuestPlayerHitCount()
	{
		return As<IQuestPlayerHitCountT>();
	}

	public static TQuestPlayerHitStatisticsUnion FromIQuestPlayerHitCount(IQuestPlayerHitCountT _iquestplayerhitcount)
	{
		return new TQuestPlayerHitStatisticsUnion
		{
			Type = TQuestPlayerHitStatistics.IQuestPlayerHitCount,
			Value = _iquestplayerhitcount
		};
	}

	public static int Pack(FlatBufferBuilder builder, TQuestPlayerHitStatisticsUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TQuestPlayerHitStatistics.IQuestPlayerBeDamage => IQuestPlayerBeDamage.Pack(builder, _o.AsIQuestPlayerBeDamage()).Value, 
			TQuestPlayerHitStatistics.IQuestPlayerHitCount => IQuestPlayerHitCount.Pack(builder, _o.AsIQuestPlayerHitCount()).Value, 
			_ => 0, 
		};
	}
}
