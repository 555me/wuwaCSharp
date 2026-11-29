using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRefreshContent
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRefreshContent Instance;

	public virtual ERefreshContent Type => (ERefreshContent)Instance.Type;

	public static IRefreshContent Create(Aki.UniverseEditor.Interface.Fbs.Component.IRefreshContent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRefreshContent
		{
			Instance = instance.Value
		};
	}
}
