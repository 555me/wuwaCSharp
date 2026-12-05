using System.Collections.Generic;

namespace CSharpScript.Game.Module.QuickHack;

public interface IQuickHackLockTargetInfo
{
	EQuickHackTargetType? HackType { get; set; }

	IEnumerable<EntityHandle> Targets { get; set; }
}
