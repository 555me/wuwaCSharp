using System.Collections.Generic;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate;

public class PackClassification
{
	public List<ResPackageInfo> MinPacks = new List<ResPackageInfo>();

	public List<ResPackageInfo> MaxPacks = new List<ResPackageInfo>();

	public long MinSize;

	public long MaxSize;
}
