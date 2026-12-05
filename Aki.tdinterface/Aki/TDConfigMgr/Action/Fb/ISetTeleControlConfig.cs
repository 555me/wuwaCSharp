using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetTeleControlConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetTeleControlConfig Instance;

	public virtual ESetTeleControlType Type => (ESetTeleControlType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static ISetTeleControlConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetTeleControlConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetTeleControlConfig
		{
			Instance = instance.Value
		};
	}
}
