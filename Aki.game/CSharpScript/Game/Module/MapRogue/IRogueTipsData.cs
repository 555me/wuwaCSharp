using System;

namespace CSharpScript.Game.Module.MapRogue;

public interface IRogueTipsData
{
	string TextId { get; set; }

	string[] TextParam { get; set; }

	Action? FinishCallback { get; set; }
}
