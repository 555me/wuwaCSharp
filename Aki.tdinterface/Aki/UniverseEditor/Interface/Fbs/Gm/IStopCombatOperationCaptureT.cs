namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IStopCombatOperationCaptureT
{
	public EGmCommand Type { get; set; }

	public IStopCombatOperationCaptureT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
