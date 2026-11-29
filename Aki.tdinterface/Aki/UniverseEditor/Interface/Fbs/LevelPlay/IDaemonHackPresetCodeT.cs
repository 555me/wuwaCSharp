namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDaemonHackPresetCodeT
{
	public string Code { get; set; }

	public bool IsCorrect { get; set; }

	public int Order { get; set; }

	public byte NullMask { get; set; }

	public IDaemonHackPresetCodeT()
	{
		Code = null;
		IsCorrect = false;
		Order = 0;
		NullMask = 0;
	}
}
