using Aki.Config;

namespace CSharpScript.Game.Module.QuickHack;

public interface IQuickHackTimeScaleManager
{
	void BeginTimeScale(QuickHackDevice config, int ownerEntityId);

	void EndTimeScale();
}
