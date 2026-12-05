using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DestroyAllChild : ActionParams
{
	private IDestroyAllChild Instance;

	public static DestroyAllChild Create(IDestroyAllChild? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DestroyAllChild
		{
			Instance = instance.Value
		};
	}
}
