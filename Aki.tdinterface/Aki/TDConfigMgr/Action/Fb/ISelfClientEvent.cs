using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISelfClientEvent : IClientEventTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISelfClientEvent Instance;

	public override EClientEventTarget Type => (EClientEventTarget)Instance.Type;

	public static ISelfClientEvent Create(Aki.UniverseEditor.Interface.Fbs.Action.ISelfClientEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISelfClientEvent
		{
			Instance = instance.Value
		};
	}
}
