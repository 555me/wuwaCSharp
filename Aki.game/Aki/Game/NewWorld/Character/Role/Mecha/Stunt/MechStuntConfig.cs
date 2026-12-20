namespace Aki.Game.NewWorld.Character.Role.Mecha.Stunt;

public sealed class MechStuntConfig(EMechStuntType stuntType, Vector? targetPosition, bool canInterrupt)
{
	public EMechStuntType StuntType { get; } = stuntType;

	public Vector? TargetPosition { get; } = targetPosition;

	public bool CanInterrupt { get; } = canInterrupt;
}
