using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EnableClientFunction : ActionParams
{
	private IEnableClientFunction Instance;

	public virtual EEnableClientFunctionType Type => (EEnableClientFunctionType)Instance.Type;

	public static EnableClientFunction Create(IEnableClientFunction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EnableClientFunction
		{
			Instance = instance.Value
		};
	}
}
