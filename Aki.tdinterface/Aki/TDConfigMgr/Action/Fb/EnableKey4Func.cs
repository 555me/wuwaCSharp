using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EnableKey4Func : ActionParams
{
	private IEnableKey4Func Instance;

	public virtual bool IsEnable => Instance.IsEnable;

	public virtual EEnableKey4FuncKey FuncKey => (EEnableKey4FuncKey)Instance.FuncKey;

	public static EnableKey4Func Create(IEnableKey4Func? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EnableKey4Func
		{
			Instance = instance.Value
		};
	}
}
