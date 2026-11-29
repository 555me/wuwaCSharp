using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RemoveNpcGroupPerform : ActionParams
{
	private IRemoveNpcGroupPerform Instance;

	public virtual string Key => Instance.Key;

	public static RemoveNpcGroupPerform Create(IRemoveNpcGroupPerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RemoveNpcGroupPerform
		{
			Instance = instance.Value
		};
	}
}
