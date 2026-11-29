using System.Collections.Generic;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackOnScreenTargetInfo : IQuickHackOnScreenTargetInfo
{
	public required Dictionary<int, int> TargetIdToIndexMap { get; set; }

	public required List<EntityHandle> Targets { get; set; }

	public required List<double> SignedScreenDistSquaredList { get; set; }

	public required List<double> DistSquaredList { get; set; }
}
