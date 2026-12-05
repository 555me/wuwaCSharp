using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IEventTypeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IEventTypeConfig Instance;

	public virtual ECommonEventType Type => (ECommonEventType)Instance.Type;

	public static IEventTypeConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IEventTypeConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEventTypeConfig
		{
			Instance = instance.Value
		};
	}
}
