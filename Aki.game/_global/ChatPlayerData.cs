public class ChatPlayerData
{
	private int PlayerId;

	private int PlayerIcon;

	private string PlayerName = "";

	private int PlayerTitleId;

	private int? PlayerTitleStarLevel;

	private int PlayerSex;

	public ChatPlayerData(int playerId)
	{
		PlayerId = playerId;
	}

	public void SetPlayerId(int playerId)
	{
		PlayerId = playerId;
	}

	public int GetPlayerId()
	{
		return PlayerId;
	}

	public void SetPlayerIcon(int? playerIcon = null)
	{
		PlayerIcon = playerIcon.GetValueOrDefault();
	}

	public int GetPlayerIcon()
	{
		return PlayerIcon;
	}

	public void SetPlayerName(string? playerName = null)
	{
		PlayerName = playerName ?? "";
	}

	public string GetPlayerName()
	{
		return PlayerName;
	}

	public void SetPlayerTitle(string playerTitleString)
	{
		if (playerTitleString.Length != 0)
		{
			string[] array = playerTitleString.Split('_');
			PlayerTitleId = int.Parse(array[0]);
			int? playerTitleStarLevel = ((array.Length == 2) ? new int?(int.Parse(array[1])) : ((int?)null));
			PlayerTitleStarLevel = playerTitleStarLevel;
		}
	}

	public void SetPlayerTitleId(int? playerTitleId = null)
	{
		PlayerTitleId = playerTitleId.GetValueOrDefault();
	}

	public void SetPlayerTitleExParam(int? playerTitleExParam = null)
	{
		PlayerTitleStarLevel = playerTitleExParam;
	}

	public int GetPlayerTitleId()
	{
		return PlayerTitleId;
	}

	public int? GetPlayerTitleStarLevel()
	{
		return PlayerTitleStarLevel;
	}

	public void SetSex(int sex)
	{
		PlayerSex = sex;
	}

	public int GetSex()
	{
		return PlayerSex;
	}
}
