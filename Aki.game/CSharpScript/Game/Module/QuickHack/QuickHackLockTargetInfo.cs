using System.Collections.Generic;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackLockTargetInfo : IQuickHackLockTargetInfo
{
	public EQuickHackTargetType? HackType { get; set; }

	public required IEnumerable<EntityHandle> Targets { get; set; }
}
