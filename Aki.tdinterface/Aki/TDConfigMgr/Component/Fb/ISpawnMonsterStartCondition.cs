using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISpawnMonsterStartCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISpawnMonsterStartCondition Instance;

	public virtual ESpawnMonsterStartCondition Type => (ESpawnMonsterStartCondition)Instance.Type;

	public static ISpawnMonsterStartCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.ISpawnMonsterStartCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpawnMonsterStartCondition
		{
			Instance = instance.Value
		};
	}
}
