using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorLookAtPositionDataT
{
	public EActorLookAtMode Type { get; set; }

	public bool Lock { get; set; }

	public IVectorInfoT Pos { get; set; }

	public byte NullMask { get; set; }

	public IActorLookAtPositionDataT()
	{
		Type = EActorLookAtMode.Talker;
		Lock = false;
		Pos = null;
		NullMask = 0;
	}
}
