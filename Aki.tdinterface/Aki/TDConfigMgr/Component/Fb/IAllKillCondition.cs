using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAllKillCondition : ISpawnMonsterCompleteCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAllKillCondition Instance;

	public override ESpawnMonsterCompleteCondition Type => (ESpawnMonsterCompleteCondition)Instance.Type;

	public static IAllKillCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.IAllKillCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAllKillCondition
		{
			Instance = instance.Value
		};
	}
}
