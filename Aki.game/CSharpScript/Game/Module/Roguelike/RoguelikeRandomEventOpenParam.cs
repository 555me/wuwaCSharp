using System;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeRandomEventOpenParam : IRoguelikeRandomEventOpenParam
{
	public int BindId { get; set; }

	public Action<int>? SelectCallback { get; set; }
}
