namespace CSharpScript.Launcher.DiffPatch.Data;

public class MoveParams
{
	public readonly LocalFileInfo OldFile;

	public readonly LocalFileInfo NewFile;

	public MoveParams(LocalFileInfo oldFile, LocalFileInfo newFile)
	{
		OldFile = oldFile;
		NewFile = newFile;
	}
}
