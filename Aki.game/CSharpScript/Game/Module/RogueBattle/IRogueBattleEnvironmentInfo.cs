using System.Collections.Generic;

namespace CSharpScript.Game.Module.RogueBattle;

public interface IRogueBattleEnvironmentInfo
{
	string Icon { get; set; }

	string TextId { get; set; }

	List<string> Param { get; set; }
}
