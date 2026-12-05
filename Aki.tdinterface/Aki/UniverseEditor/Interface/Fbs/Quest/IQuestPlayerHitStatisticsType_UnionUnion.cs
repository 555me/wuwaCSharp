using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestPlayerHitStatisticsType_UnionUnion
{
	public IQuestPlayerHitStatisticsType_Union Type { get; set; }

	public object Value { get; set; }

	public IQuestPlayerHitStatisticsType_UnionUnion()
	{
		Type = IQuestPlayerHitStatisticsType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IQuestPlayerHitStatisticsTypeT AsIQuestPlayerHitStatisticsType()
	{
		return As<IQuestPlayerHitStatisticsTypeT>();
	}

	public static IQuestPlayerHitStatisticsType_UnionUnion FromIQuestPlayerHitStatisticsType(IQuestPlayerHitStatisticsTypeT _iquestplayerhitstatisticstype)
	{
		return new IQuestPlayerHitStatisticsType_UnionUnion
		{
			Type = IQuestPlayerHitStatisticsType_Union.IQuestPlayerHitStatisticsType,
			Value = _iquestplayerhitstatisticstype
		};
	}

	public IQuestPlayerHitCountT AsIQuestPlayerHitCount()
	{
		return As<IQuestPlayerHitCountT>();
	}

	public static IQuestPlayerHitStatisticsType_UnionUnion FromIQuestPlayerHitCount(IQuestPlayerHitCountT _iquestplayerhitcount)
	{
		return new IQuestPlayerHitStatisticsType_UnionUnion
		{
			Type = IQuestPlayerHitStatisticsType_Union.IQuestPlayerHitCount,
			Value = _iquestplayerhitcount
		};
	}

	public IQuestPlayerBeDamageT AsIQuestPlayerBeDamage()
	{
		return As<IQuestPlayerBeDamageT>();
	}

	public static IQuestPlayerHitStatisticsType_UnionUnion FromIQuestPlayerBeDamage(IQuestPlayerBeDamageT _iquestplayerbedamage)
	{
		return new IQuestPlayerHitStatisticsType_UnionUnion
		{
			Type = IQuestPlayerHitStatisticsType_Union.IQuestPlayerBeDamage,
			Value = _iquestplayerbedamage
		};
	}

	public static int Pack(FlatBufferBuilder builder, IQuestPlayerHitStatisticsType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IQuestPlayerHitStatisticsType_Union.IQuestPlayerHitStatisticsType => IQuestPlayerHitStatisticsType.Pack(builder, _o.AsIQuestPlayerHitStatisticsType()).Value, 
			IQuestPlayerHitStatisticsType_Union.IQuestPlayerHitCount => IQuestPlayerHitCount.Pack(builder, _o.AsIQuestPlayerHitCount()).Value, 
			IQuestPlayerHitStatisticsType_Union.IQuestPlayerBeDamage => IQuestPlayerBeDamage.Pack(builder, _o.AsIQuestPlayerBeDamage()).Value, 
			_ => 0, 
		};
	}
}
