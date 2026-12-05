using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInteractFlow : IInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInteractFlow Instance;

	private PlayFlow? _FlowCache;

	private bool _FlowInited;

	public override EInteractOption Type => (EInteractOption)Instance.Type;

	public virtual PlayFlow Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			_FlowCache = PlayFlow.Create(Instance.Flow);
			return _FlowCache;
		}
	}

	public static IInteractFlow Create(Aki.UniverseEditor.Interface.Fbs.Action.IInteractFlow? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractFlow
		{
			Instance = instance.Value
		};
	}
}
