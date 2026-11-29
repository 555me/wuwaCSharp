using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITrapDefensePlayerOperationSpawnMonster : ITrapDefensePlayerOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITrapDefensePlayerOperationSpawnMonster Instance;

	public override ETrapDefensePlayerOperationType Type => (ETrapDefensePlayerOperationType)Instance.Type;

	public static ITrapDefensePlayerOperationSpawnMonster Create(Aki.UniverseEditor.Interface.Fbs.Action.ITrapDefensePlayerOperationSpawnMonster? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrapDefensePlayerOperationSpawnMonster
		{
			Instance = instance.Value
		};
	}
}
