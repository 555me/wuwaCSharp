using System.Collections.Generic;

namespace CSharpScript.Game.Module.QuickHack;

public interface IQuickHackOnScreenTargetInfo
{
	Dictionary<int, int> TargetIdToIndexMap { get; set; }

	List<EntityHandle> Targets { get; set; }

	List<double> SignedScreenDistSquaredList { get; set; }

	List<double> DistSquaredList { get; set; }
}
