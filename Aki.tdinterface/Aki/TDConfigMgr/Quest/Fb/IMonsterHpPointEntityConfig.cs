using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IMonsterHpPointEntityConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IMonsterHpPointEntityConfig Instance;

	public virtual int EntityId => Instance.EntityId;

	public virtual int PointOfEveryOnePercentHp => Instance.PointOfEveryOnePercentHp;

	public static IMonsterHpPointEntityConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IMonsterHpPointEntityConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterHpPointEntityConfig
		{
			Instance = instance.Value
		};
	}
}
