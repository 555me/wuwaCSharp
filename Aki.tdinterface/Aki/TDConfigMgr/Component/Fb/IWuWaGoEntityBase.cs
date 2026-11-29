using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWuWaGoEntityBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoEntityBase Instance;

	public virtual EWuWaGoEntityType Type => (EWuWaGoEntityType)Instance.Type;

	public static IWuWaGoEntityBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoEntityBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWuWaGoEntityBase
		{
			Instance = instance.Value
		};
	}
}
