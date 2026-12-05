using System.Collections.Generic;

namespace CSharpScript.Launcher.Update;

public interface IRevertVersionInfo
{
	bool NeedRevert { get; set; }

	HashSet<string> Paks { get; set; }

	HashSet<string> Files { get; set; }
}
