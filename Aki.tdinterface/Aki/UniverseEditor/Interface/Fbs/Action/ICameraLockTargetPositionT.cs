using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraLockTargetPositionT
{
	public ECameraLockTargetType Type { get; set; }

	public IVectorInfoT Pos { get; set; }

	public ICameraLockTargetPositionT()
	{
		Type = ECameraLockTargetType.TargetPosition;
		Pos = null;
	}
}
