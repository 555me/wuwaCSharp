using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPhoneSystemInteractBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPhoneSystemInteractBase Instance;

	public virtual EPhoneSystemInteractType Type => (EPhoneSystemInteractType)Instance.Type;

	public static IPhoneSystemInteractBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IPhoneSystemInteractBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPhoneSystemInteractBase
		{
			Instance = instance.Value
		};
	}
}
