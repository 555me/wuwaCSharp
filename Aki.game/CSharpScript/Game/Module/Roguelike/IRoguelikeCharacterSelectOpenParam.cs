using System.Collections.Generic;

namespace CSharpScript.Game.Module.Roguelike;

public interface IRoguelikeCharacterSelectOpenParam
{
	int Index { get; set; }

	List<int> RoomIdList { get; set; }
}
