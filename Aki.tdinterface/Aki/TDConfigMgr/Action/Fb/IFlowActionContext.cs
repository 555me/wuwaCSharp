using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowActionContext : IActionContextType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowActionContext Instance;

	public new virtual string Type => Instance.Type;

	public static IFlowActionContext Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowActionContext? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowActionContext
		{
			Instance = instance.Value
		};
	}
}
