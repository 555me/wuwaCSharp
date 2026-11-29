using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IMonsterPointEntityConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IMonsterPointEntityConfig Instance;

	public virtual int EntityId => Instance.EntityId;

	public virtual int Point => Instance.Point;

	public static IMonsterPointEntityConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IMonsterPointEntityConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterPointEntityConfig
		{
			Instance = instance.Value
		};
	}
}
