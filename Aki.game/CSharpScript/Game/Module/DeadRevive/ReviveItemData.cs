using System.Collections.Generic;

namespace CSharpScript.Game.Module.DeadRevive;

public class ReviveItemData
{
	public int PlayerId;

	public int ChoseId;

	public IReadOnlyList<int> ItemIdList;

	public ReviveItemData(int playerId, IReadOnlyList<int> itemIdMap, int choseId)
	{
		PlayerId = playerId;
		ItemIdList = itemIdMap;
		ChoseId = choseId;
	}
}
