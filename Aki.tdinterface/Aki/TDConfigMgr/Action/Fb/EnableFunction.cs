using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EnableFunction : ActionParams
{
	private IEnableFunction Instance;

	public virtual EEnableFunctionType Type => (EEnableFunctionType)Instance.Type;

	public static EnableFunction Create(IEnableFunction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EnableFunction
		{
			Instance = instance.Value
		};
	}
}
