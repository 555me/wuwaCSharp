using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICheckClimbT
{
	public IVectorInfoT Direction { get; set; }

	public int Distance { get; set; }

	public int FallBackClimbPointId { get; set; }

	public byte NullMask { get; set; }

	public ICheckClimbT()
	{
		Direction = null;
		Distance = 0;
		FallBackClimbPointId = 0;
		NullMask = 0;
	}
}
