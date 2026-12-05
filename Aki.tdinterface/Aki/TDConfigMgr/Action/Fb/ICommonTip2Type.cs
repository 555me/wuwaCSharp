using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonTip2Type
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonTip2Type Instance;

	public virtual ECommonTip2Type Type => (ECommonTip2Type)Instance.Type;

	public static ICommonTip2Type Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonTip2Type? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonTip2Type
		{
			Instance = instance.Value
		};
	}
}
