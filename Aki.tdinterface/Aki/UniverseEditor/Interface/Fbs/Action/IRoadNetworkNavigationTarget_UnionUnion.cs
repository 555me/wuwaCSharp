using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRoadNetworkNavigationTarget_UnionUnion
{
	public IRoadNetworkNavigationTarget_Union Type { get; set; }

	public object Value { get; set; }

	public IRoadNetworkNavigationTarget_UnionUnion()
	{
		Type = IRoadNetworkNavigationTarget_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRoadNetworkNavigationTargetT AsIRoadNetworkNavigationTarget()
	{
		return As<IRoadNetworkNavigationTargetT>();
	}

	public static IRoadNetworkNavigationTarget_UnionUnion FromIRoadNetworkNavigationTarget(IRoadNetworkNavigationTargetT _iroadnetworknavigationtarget)
	{
		return new IRoadNetworkNavigationTarget_UnionUnion
		{
			Type = IRoadNetworkNavigationTarget_Union.IRoadNetworkNavigationTarget,
			Value = _iroadnetworknavigationtarget
		};
	}

	public ISceneItemRoadNetworkNavigationT AsISceneItemRoadNetworkNavigation()
	{
		return As<ISceneItemRoadNetworkNavigationT>();
	}

	public static IRoadNetworkNavigationTarget_UnionUnion FromISceneItemRoadNetworkNavigation(ISceneItemRoadNetworkNavigationT _isceneitemroadnetworknavigation)
	{
		return new IRoadNetworkNavigationTarget_UnionUnion
		{
			Type = IRoadNetworkNavigationTarget_Union.ISceneItemRoadNetworkNavigation,
			Value = _isceneitemroadnetworknavigation
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRoadNetworkNavigationTarget_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRoadNetworkNavigationTarget_Union.IRoadNetworkNavigationTarget => IRoadNetworkNavigationTarget.Pack(builder, _o.AsIRoadNetworkNavigationTarget()).Value, 
			IRoadNetworkNavigationTarget_Union.ISceneItemRoadNetworkNavigation => ISceneItemRoadNetworkNavigation.Pack(builder, _o.AsISceneItemRoadNetworkNavigation()).Value, 
			_ => 0, 
		};
	}
}
