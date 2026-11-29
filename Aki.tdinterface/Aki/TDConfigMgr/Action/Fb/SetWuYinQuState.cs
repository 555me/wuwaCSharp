using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetWuYinQuState : ActionParams
{
	private ISetWuYinQuState Instance;

	public virtual string WuYinQuName => Instance.WuYinQuName;

	public virtual EWuYinQuState State => (EWuYinQuState)Instance.State;

	public static SetWuYinQuState Create(ISetWuYinQuState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetWuYinQuState
		{
			Instance = instance.Value
		};
	}
}
