using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPatrolPositionRefresh_UnionUnion
{
	public IPatrolPositionRefresh_Union Type { get; set; }

	public object Value { get; set; }

	public IPatrolPositionRefresh_UnionUnion()
	{
		Type = IPatrolPositionRefresh_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPatrolPositionRefreshT AsIPatrolPositionRefresh()
	{
		return As<IPatrolPositionRefreshT>();
	}

	public static IPatrolPositionRefresh_UnionUnion FromIPatrolPositionRefresh(IPatrolPositionRefreshT _ipatrolpositionrefresh)
	{
		return new IPatrolPositionRefresh_UnionUnion
		{
			Type = IPatrolPositionRefresh_Union.IPatrolPositionRefresh,
			Value = _ipatrolpositionrefresh
		};
	}

	public IPatrolPositionRefreshAtNearestSplinePointToPlayerT AsIPatrolPositionRefreshAtNearestSplinePointToPlayer()
	{
		return As<IPatrolPositionRefreshAtNearestSplinePointToPlayerT>();
	}

	public static IPatrolPositionRefresh_UnionUnion FromIPatrolPositionRefreshAtNearestSplinePointToPlayer(IPatrolPositionRefreshAtNearestSplinePointToPlayerT _ipatrolpositionrefreshatnearestsplinepointtoplayer)
	{
		return new IPatrolPositionRefresh_UnionUnion
		{
			Type = IPatrolPositionRefresh_Union.IPatrolPositionRefreshAtNearestSplinePointToPlayer,
			Value = _ipatrolpositionrefreshatnearestsplinepointtoplayer
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPatrolPositionRefresh_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPatrolPositionRefresh_Union.IPatrolPositionRefresh => IPatrolPositionRefresh.Pack(builder, _o.AsIPatrolPositionRefresh()).Value, 
			IPatrolPositionRefresh_Union.IPatrolPositionRefreshAtNearestSplinePointToPlayer => IPatrolPositionRefreshAtNearestSplinePointToPlayer.Pack(builder, _o.AsIPatrolPositionRefreshAtNearestSplinePointToPlayer()).Value, 
			_ => 0, 
		};
	}
}
