using System.Collections.Generic;

namespace CSharpScript.Launcher.SoPatch;

public class SoVersion
{
	public int CurVer = -1;

	public Dictionary<int, VersionInfo> Versions = new Dictionary<int, VersionInfo>();

	public int UpdateTime = -1;
}
