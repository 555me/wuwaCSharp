using Aki.Config;

namespace CSharpScript.Game.Module.Sheriff;

public interface ISheriffProgressPopInfo
{
	SheriffProgress Progress { get; set; }

	bool NeedAnim { get; set; }
}
