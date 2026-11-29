using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDurabilityState
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDurabilityState Instance;

	public virtual int Durability => Instance.Durability;

	public virtual string State => Instance.State;

	public static IDurabilityState Create(Aki.UniverseEditor.Interface.Fbs.Component.IDurabilityState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDurabilityState
		{
			Instance = instance.Value
		};
	}
}
