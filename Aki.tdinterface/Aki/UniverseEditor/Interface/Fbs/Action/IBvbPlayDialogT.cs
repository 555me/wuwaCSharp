namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBvbPlayDialogT
{
	public EBvbPlayDialogType DialogType { get; set; }

	public IBvbPlayDialogT()
	{
		DialogType = EBvbPlayDialogType.DungeonBegin;
	}
}
