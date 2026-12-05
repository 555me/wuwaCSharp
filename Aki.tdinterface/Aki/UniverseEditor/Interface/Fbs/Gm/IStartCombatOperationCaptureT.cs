namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IStartCombatOperationCaptureT
{
	public EGmCommand Type { get; set; }

	public string FileId { get; set; }

	public IStartCombatOperationCaptureT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		FileId = null;
	}
}
