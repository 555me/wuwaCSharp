namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISeamlessTeleportFinishConfigT
{
	public bool IsNotStopScreenEffect { get; set; }

	public int EffectExtraState { get; set; }

	public byte NullMask { get; set; }

	public ISeamlessTeleportFinishConfigT()
	{
		IsNotStopScreenEffect = false;
		EffectExtraState = 0;
		NullMask = 0;
	}
}
