namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraLockTargetBaseT
{
	public ECameraLockTargetType Type { get; set; }

	public ICameraLockTargetBaseT()
	{
		Type = ECameraLockTargetType.TargetPosition;
	}
}
