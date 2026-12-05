using System;

namespace CSharpScript.Game.Module.Roguelike;

public interface IRoguelikeRandomEventOpenParam
{
	int BindId { get; set; }

	Action<int>? SelectCallback { get; set; }
}
