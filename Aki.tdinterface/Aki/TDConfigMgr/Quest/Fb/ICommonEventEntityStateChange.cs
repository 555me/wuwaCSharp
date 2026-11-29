using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ICommonEventEntityStateChange : IEventTypeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ICommonEventEntityStateChange Instance;

	public override ECommonEventType Type => (ECommonEventType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static ICommonEventEntityStateChange Create(Aki.UniverseEditor.Interface.Fbs.Quest.ICommonEventEntityStateChange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonEventEntityStateChange
		{
			Instance = instance.Value
		};
	}
}
