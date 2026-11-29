using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ActivateGiantTotalProgressNode : ActionParams
{
	private IActivateGiantTotalProgressNode Instance;

	public static ActivateGiantTotalProgressNode Create(IActivateGiantTotalProgressNode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ActivateGiantTotalProgressNode
		{
			Instance = instance.Value
		};
	}
}
