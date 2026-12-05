using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICustomScreenLoadingTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICustomScreenLoadingTypeBase Instance;

	public virtual ECustomScreenLoading Type => (ECustomScreenLoading)Instance.Type;

	public static ICustomScreenLoadingTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ICustomScreenLoadingTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICustomScreenLoadingTypeBase
		{
			Instance = instance.Value
		};
	}
}
