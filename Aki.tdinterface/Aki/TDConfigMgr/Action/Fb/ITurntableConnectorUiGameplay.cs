using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITurntableConnectorUiGameplay : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITurntableConnectorUiGameplay Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static ITurntableConnectorUiGameplay Create(Aki.UniverseEditor.Interface.Fbs.Action.ITurntableConnectorUiGameplay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITurntableConnectorUiGameplay
		{
			Instance = instance.Value
		};
	}
}
