using System.Collections.Generic;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class PatchParams
{
	public bool PatchSuccess;

	public readonly LocalFileInfo DiffFile;

	public readonly string OldDir;

	public readonly string NewDir;

	public readonly List<LocalFileInfo> OldModify;

	public readonly Dictionary<string, LocalFileInfo> OldDelete = new Dictionary<string, LocalFileInfo>();

	public readonly Dictionary<string, LocalFileInfo> AllDestFiles;

	public readonly long CopySize;

	public readonly long NewRefSize;

	public bool PatchAlreadyReturned;

	public PatchParams(LocalFileInfo diffFile, string oldDir, string newDir, List<LocalFileInfo> oldModify, Dictionary<string, LocalFileInfo> allDestFiles, long copySize, long newRefSize)
	{
		DiffFile = diffFile;
		OldDir = oldDir;
		NewDir = newDir;
		OldModify = oldModify;
		AllDestFiles = allDestFiles;
		CopySize = copySize;
		NewRefSize = newRefSize;
	}
}
