using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRefreshRule
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRefreshRule Instance;

	public virtual ERefreshRule Type => (ERefreshRule)Instance.Type;

	public static IRefreshRule Create(Aki.UniverseEditor.Interface.Fbs.Component.IRefreshRule? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRefreshRule
		{
			Instance = instance.Value
		};
	}
}
