using System.Collections.Generic;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleEnvironmentInfo : IRogueBattleEnvironmentInfo
{
	public string Icon { get; set; } = string.Empty;

	public string TextId { get; set; } = string.Empty;

	public List<string> Param { get; set; } = new List<string>();
}
