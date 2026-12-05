using System.Collections.Generic;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeCharacterSelectOpenParam : IRoguelikeCharacterSelectOpenParam
{
	public int Index { get; set; }

	public List<int> RoomIdList { get; set; }
}
