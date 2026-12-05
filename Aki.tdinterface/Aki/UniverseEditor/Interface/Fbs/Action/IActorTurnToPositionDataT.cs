using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorTurnToPositionDataT
{
	public EActorTurnToMode Type { get; set; }

	public IVectorInfoT Pos { get; set; }

	public IActorTurnToPositionDataT()
	{
		Type = EActorTurnToMode.Talker;
		Pos = null;
	}
}
