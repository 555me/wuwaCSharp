using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IStateElementalEnableConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IStateElementalEnableConfig Instance;

	public virtual string State => Instance.State;

	public virtual bool ElementalEnable => Instance.ElementalEnable;

	public static IStateElementalEnableConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IStateElementalEnableConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStateElementalEnableConfig
		{
			Instance = instance.Value
		};
	}
}
