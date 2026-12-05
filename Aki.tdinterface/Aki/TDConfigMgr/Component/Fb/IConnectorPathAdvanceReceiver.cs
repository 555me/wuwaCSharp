using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IConnectorPathAdvanceReceiver
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IConnectorPathAdvanceReceiver Instance;

	public virtual string ConnectedState => Instance.ConnectedState;

	public virtual string DisconnectedState => Instance.DisconnectedState;

	public static IConnectorPathAdvanceReceiver Create(Aki.UniverseEditor.Interface.Fbs.Component.IConnectorPathAdvanceReceiver? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IConnectorPathAdvanceReceiver
		{
			Instance = instance.Value
		};
	}
}
