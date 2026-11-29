using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGameplayDataPersistenceTetrisBoardGameT
{
	public EDataPersistenceGameplayType Type { get; set; }

	public TVarRefUnion HighestScoreSyncVar { get; set; }

	public IGameplayDataPersistenceTetrisBoardGameT()
	{
		Type = EDataPersistenceGameplayType.TetrisBoardGame;
		HighestScoreSyncVar = null;
	}
}
