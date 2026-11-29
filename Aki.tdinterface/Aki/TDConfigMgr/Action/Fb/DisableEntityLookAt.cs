using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DisableEntityLookAt : ActionParams
{
	private IDisableEntityLookAt Instance;

	public virtual string Key => Instance.Key;

	public static DisableEntityLookAt Create(IDisableEntityLookAt? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DisableEntityLookAt
		{
			Instance = instance.Value
		};
	}
}
