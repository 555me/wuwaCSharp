using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISpawnMonsterCompleteCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISpawnMonsterCompleteCondition Instance;

	public virtual ESpawnMonsterCompleteCondition Type => (ESpawnMonsterCompleteCondition)Instance.Type;

	public static ISpawnMonsterCompleteCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.ISpawnMonsterCompleteCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpawnMonsterCompleteCondition
		{
			Instance = instance.Value
		};
	}
}
