using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IItemGetUiConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IItemGetUiConfigBase Instance;

	public virtual EItemGetUiType Type => (EItemGetUiType)Instance.Type;

	public static IItemGetUiConfigBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IItemGetUiConfigBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IItemGetUiConfigBase
		{
			Instance = instance.Value
		};
	}
}
