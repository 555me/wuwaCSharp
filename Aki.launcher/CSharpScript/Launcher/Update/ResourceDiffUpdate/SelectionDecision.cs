using System.Collections.Generic;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate;

public class SelectionDecision
{
	public long MinSize;

	public long MaxSize;

	public List<ResPackageInfo> MinPacks = new List<ResPackageInfo>();

	public List<ResPackageInfo> MaxPacks = new List<ResPackageInfo>();
}
