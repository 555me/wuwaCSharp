using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class CallFunction : ActionParams
{
	private ICallFunction Instance;

	public virtual string Name => Instance.Name;

	public static CallFunction Create(ICallFunction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new CallFunction
		{
			Instance = instance.Value
		};
	}
}
