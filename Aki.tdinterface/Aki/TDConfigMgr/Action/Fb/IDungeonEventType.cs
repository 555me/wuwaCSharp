using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDungeonEventType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDungeonEventType Instance;

	public virtual EDungeonEventType Type => (EDungeonEventType)Instance.Type;

	public static IDungeonEventType Create(Aki.UniverseEditor.Interface.Fbs.Action.IDungeonEventType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDungeonEventType
		{
			Instance = instance.Value
		};
	}
}
