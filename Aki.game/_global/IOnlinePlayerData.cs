using System.Collections.Generic;
using Aki.Protocol;

public interface IOnlinePlayerData : IPlayerData
{
	int HeadId { get; }

	int Level { get; }

	string Name { get; }

	int PlayerTitleId { get; }

	int PlayerTitleStarLevel { get; }

	int Sex { get; }

	PlayerDetails PlayerDetails { get; }

	int CurUsingCardId { get; }

	List<PersonalCardData> CardUnlockList { get; }

	string ThirdPartyUserId { get; }

	bool GetIfCanShowInHallList(Dictionary<string, bool>? blockMap = null);
}
