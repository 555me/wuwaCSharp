using System.Collections.Generic;

namespace CSharpScript.Launcher.Update;

public class RevertVersionInfo : IRevertVersionInfo
{
	public bool NeedRevert { get; set; }

	public HashSet<string> Paks { get; set; } = new HashSet<string>();

	public HashSet<string> Files { get; set; } = new HashSet<string>();
}
