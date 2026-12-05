using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Core.Common;

public class OnlineTeamData : IOnlinePlayerData, IPlayerData
{
	private readonly int PlayerIdInternal;

	private string NameInternal;

	private int HeadIdInternal;

	private int LevelInternal;

	private string SignatureInternal;

	private int PlayerTitleIdInternal;

	private int PlayerTitleStarLevelInternal;

	private int SexInternal;

	private PlayerDetails PlayerDetailsInternal;

	private List<PersonalCardData> _cardUnlockList = new List<PersonalCardData>();

	private int PlayerNumberInternal;

	private ENetPingState PingStateInternal;

	private readonly int WorldLevelInternal = 1;

	private int CurUsingCardIdInternal;

	public List<PersonalCardData> CardUnlockList => _cardUnlockList;

	public int CurUsingCardId => CurUsingCardIdInternal;

	public int PlayerId => PlayerIdInternal;

	public int HeadId
	{
		get
		{
			return HeadIdInternal;
		}
		set
		{
			HeadIdInternal = value;
		}
	}

	public int Level
	{
		get
		{
			return LevelInternal;
		}
		set
		{
			LevelInternal = value;
		}
	}

	public string Name
	{
		get
		{
			return GetFormationName();
		}
		set
		{
			NameInternal = value;
		}
	}

	public int PlayerTitleId => PlayerTitleIdInternal;

	public int PlayerTitleStarLevel => PlayerTitleStarLevelInternal;

	public int Sex
	{
		get
		{
			return SexInternal;
		}
		set
		{
			SexInternal = value;
		}
	}

	public int WorldLevel => WorldLevelInternal;

	public string PlayerName => GetFormationName();

	public string Signature
	{
		get
		{
			return SignatureInternal;
		}
		set
		{
			SignatureInternal = value;
		}
	}

	public int PlayerNumber
	{
		get
		{
			return PlayerNumberInternal;
		}
		set
		{
			PlayerNumberInternal = value;
		}
	}

	public bool IsSelf => PlayerId == PlayerInfoModel.Instance.GetId();

	public ENetPingState PingState
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return PingStateInternal;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			PingStateInternal = value;
		}
	}

	public PlayerDetails PlayerDetails
	{
		get
		{
			return PlayerDetailsInternal;
		}
		set
		{
			PlayerDetailsInternal = value;
		}
	}

	public string ThirdPartyUserId
	{
		get
		{
			if (Info.Instance.IsPs5Platform())
			{
				return PlayerDetailsInternal.PsnAccountId;
			}
			return PlayerDetailsInternal.XboxUserId;
		}
	}

	public string ThirdPartyOnlineId
	{
		get
		{
			if (Info.Instance.IsPs5Platform())
			{
				return PlayerDetailsInternal.PsnOnlineId;
			}
			return PlayerDetailsInternal.XboxOnlineId;
		}
	}

	public string ThirdAvoidId
	{
		get
		{
			if (Info.Instance.IsPs5Platform())
			{
				return PlayerDetailsInternal.PsnAccountId;
			}
			return PlayerDetailsInternal.XboxAccountId;
		}
	}

	public OnlineTeamData(string name, int playerId, int level, int headId, string signature, int playerNumber, PlayerDetails playerDetails, ENetPingState ping, int playerTitleId, int playerTitleStarLevel, int sex, int worldLevel)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		NameInternal = name;
		PlayerIdInternal = playerId;
		LevelInternal = level;
		HeadIdInternal = headId;
		SignatureInternal = signature;
		PlayerNumber = playerNumber;
		PlayerDetailsInternal = playerDetails;
		PingStateInternal = (ENetPingState)1;
		PlayerTitleIdInternal = playerTitleId;
		PlayerTitleStarLevelInternal = playerTitleStarLevel;
		SexInternal = sex;
		WorldLevelInternal = worldLevel;
		foreach (int cardShow in playerDetails.CardShowList)
		{
			CardUnlockList.Add(new PersonalCardData(cardShow, isRead: true, isUnLock: true));
		}
		CurUsingCardIdInternal = playerDetails.CurCard;
	}

	public void SetPlayerTitleInfo(string playerTitleString)
	{
		if (playerTitleString.Length != 0)
		{
			string[] array = playerTitleString.Split('_');
			PlayerTitleIdInternal = int.Parse(array[0]);
			int playerTitleStarLevelInternal = ((array.Length == 2) ? int.Parse(array[1]) : 0);
			PlayerTitleStarLevelInternal = playerTitleStarLevelInternal;
		}
	}

	public string GetRawName()
	{
		return NameInternal;
	}

	public string GetOnlineName()
	{
		if (!Info.Instance.IsPs5Platform())
		{
			return PlayerDetails.XboxOnlineId;
		}
		return PlayerDetails.PsnOnlineId;
	}

	public string GetFormationName()
	{
		if (KuroSdkController.Instance.NeedShowThirdPartyId())
		{
			string text = (Info.Instance.IsPs5Platform() ? PlayerDetails.PsnOnlineId : PlayerDetails.XboxOnlineId);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		return NameInternal;
	}

	public bool GetIfCanShowInHallList(Dictionary<string, bool>? blockMap = null)
	{
		if (blockMap != null)
		{
			return !blockMap.ContainsKey(ThirdAvoidId);
		}
		return true;
	}
}
