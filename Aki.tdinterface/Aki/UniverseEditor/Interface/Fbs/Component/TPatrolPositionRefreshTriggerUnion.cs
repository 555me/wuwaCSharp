using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TPatrolPositionRefreshTriggerUnion
{
	public TPatrolPositionRefreshTrigger Type { get; set; }

	public object Value { get; set; }

	public TPatrolPositionRefreshTriggerUnion()
	{
		Type = TPatrolPositionRefreshTrigger.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPatrolPositionRefreshOnEntityAwakeT AsIPatrolPositionRefreshOnEntityAwake()
	{
		return As<IPatrolPositionRefreshOnEntityAwakeT>();
	}

	public static TPatrolPositionRefreshTriggerUnion FromIPatrolPositionRefreshOnEntityAwake(IPatrolPositionRefreshOnEntityAwakeT _ipatrolpositionrefreshonentityawake)
	{
		return new TPatrolPositionRefreshTriggerUnion
		{
			Type = TPatrolPositionRefreshTrigger.IPatrolPositionRefreshOnEntityAwake,
			Value = _ipatrolpositionrefreshonentityawake
		};
	}

	public IPatrolPositionRefreshOnEntityVisibilityShownT AsIPatrolPositionRefreshOnEntityVisibilityShown()
	{
		return As<IPatrolPositionRefreshOnEntityVisibilityShownT>();
	}

	public static TPatrolPositionRefreshTriggerUnion FromIPatrolPositionRefreshOnEntityVisibilityShown(IPatrolPositionRefreshOnEntityVisibilityShownT _ipatrolpositionrefreshonentityvisibilityshown)
	{
		return new TPatrolPositionRefreshTriggerUnion
		{
			Type = TPatrolPositionRefreshTrigger.IPatrolPositionRefreshOnEntityVisibilityShown,
			Value = _ipatrolpositionrefreshonentityvisibilityshown
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPatrolPositionRefreshTriggerUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPatrolPositionRefreshTrigger.IPatrolPositionRefreshOnEntityAwake => IPatrolPositionRefreshOnEntityAwake.Pack(builder, _o.AsIPatrolPositionRefreshOnEntityAwake()).Value, 
			TPatrolPositionRefreshTrigger.IPatrolPositionRefreshOnEntityVisibilityShown => IPatrolPositionRefreshOnEntityVisibilityShown.Pack(builder, _o.AsIPatrolPositionRefreshOnEntityVisibilityShown()).Value, 
			_ => 0, 
		};
	}
}
