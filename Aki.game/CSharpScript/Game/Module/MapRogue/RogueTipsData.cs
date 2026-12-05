using System;

namespace CSharpScript.Game.Module.MapRogue;

public class RogueTipsData : IRogueTipsData
{
	public string TextId { get; set; }

	public string[] TextParam { get; set; }

	public Action? FinishCallback { get; set; }
}
