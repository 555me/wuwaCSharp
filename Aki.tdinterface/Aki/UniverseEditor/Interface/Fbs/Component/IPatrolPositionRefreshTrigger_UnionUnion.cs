using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPatrolPositionRefreshTrigger_UnionUnion
{
	public IPatrolPositionRefreshTrigger_Union Type { get; set; }

	public object Value { get; set; }

	public IPatrolPositionRefreshTrigger_UnionUnion()
	{
		Type = IPatrolPositionRefreshTrigger_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPatrolPositionRefreshTriggerT AsIPatrolPositionRefreshTrigger()
	{
		return As<IPatrolPositionRefreshTriggerT>();
	}

	public static IPatrolPositionRefreshTrigger_UnionUnion FromIPatrolPositionRefreshTrigger(IPatrolPositionRefreshTriggerT _ipatrolpositionrefreshtrigger)
	{
		return new IPatrolPositionRefreshTrigger_UnionUnion
		{
			Type = IPatrolPositionRefreshTrigger_Union.IPatrolPositionRefreshTrigger,
			Value = _ipatrolpositionrefreshtrigger
		};
	}

	public IPatrolPositionRefreshOnEntityAwakeT AsIPatrolPositionRefreshOnEntityAwake()
	{
		return As<IPatrolPositionRefreshOnEntityAwakeT>();
	}

	public static IPatrolPositionRefreshTrigger_UnionUnion FromIPatrolPositionRefreshOnEntityAwake(IPatrolPositionRefreshOnEntityAwakeT _ipatrolpositionrefreshonentityawake)
	{
		return new IPatrolPositionRefreshTrigger_UnionUnion
		{
			Type = IPatrolPositionRefreshTrigger_Union.IPatrolPositionRefreshOnEntityAwake,
			Value = _ipatrolpositionrefreshonentityawake
		};
	}

	public IPatrolPositionRefreshOnEntityVisibilityShownT AsIPatrolPositionRefreshOnEntityVisibilityShown()
	{
		return As<IPatrolPositionRefreshOnEntityVisibilityShownT>();
	}

	public static IPatrolPositionRefreshTrigger_UnionUnion FromIPatrolPositionRefreshOnEntityVisibilityShown(IPatrolPositionRefreshOnEntityVisibilityShownT _ipatrolpositionrefreshonentityvisibilityshown)
	{
		return new IPatrolPositionRefreshTrigger_UnionUnion
		{
			Type = IPatrolPositionRefreshTrigger_Union.IPatrolPositionRefreshOnEntityVisibilityShown,
			Value = _ipatrolpositionrefreshonentityvisibilityshown
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPatrolPositionRefreshTrigger_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPatrolPositionRefreshTrigger_Union.IPatrolPositionRefreshTrigger => IPatrolPositionRefreshTrigger.Pack(builder, _o.AsIPatrolPositionRefreshTrigger()).Value, 
			IPatrolPositionRefreshTrigger_Union.IPatrolPositionRefreshOnEntityAwake => IPatrolPositionRefreshOnEntityAwake.Pack(builder, _o.AsIPatrolPositionRefreshOnEntityAwake()).Value, 
			IPatrolPositionRefreshTrigger_Union.IPatrolPositionRefreshOnEntityVisibilityShown => IPatrolPositionRefreshOnEntityVisibilityShown.Pack(builder, _o.AsIPatrolPositionRefreshOnEntityVisibilityShown()).Value, 
			_ => 0, 
		};
	}
}
