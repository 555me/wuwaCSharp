using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class OpenSystemFunction : ActionParams
{
	private IOpenSystemFunction Instance;

	public virtual int FunctionId => Instance.FunctionId;

	public static OpenSystemFunction Create(IOpenSystemFunction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new OpenSystemFunction
		{
			Instance = instance.Value
		};
	}
}
