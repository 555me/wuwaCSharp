namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IRecordCombatOperationCaptureCheckpointT
{
	public EGmCommand Type { get; set; }

	public IRecordCombatOperationCaptureCheckpointT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
