using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDefaultAkEvent : IAkEventTypeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDefaultAkEvent Instance;

	public override EAkEventType Type => (EAkEventType)Instance.Type;

	public static IDefaultAkEvent Create(Aki.UniverseEditor.Interface.Fbs.Component.IDefaultAkEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDefaultAkEvent
		{
			Instance = instance.Value
		};
	}
}
