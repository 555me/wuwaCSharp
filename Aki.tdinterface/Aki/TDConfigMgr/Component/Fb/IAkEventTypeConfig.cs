using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAkEventTypeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAkEventTypeConfig Instance;

	public virtual EAkEventType Type => (EAkEventType)Instance.Type;

	public static IAkEventTypeConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IAkEventTypeConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAkEventTypeConfig
		{
			Instance = instance.Value
		};
	}
}
