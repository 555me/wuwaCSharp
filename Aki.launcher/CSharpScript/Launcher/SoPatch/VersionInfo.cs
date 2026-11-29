using System.Collections.Generic;

namespace CSharpScript.Launcher.SoPatch;

public class VersionInfo
{
	public int VerNum;

	public bool IsPublished;

	public List<MobileFilter> Filters = new List<MobileFilter>();

	public GrayInfo? Gray;

	public SoPatchFileInfo? PatchInfo;
}
