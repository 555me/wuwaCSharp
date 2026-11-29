using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Core.Common;

public class OnlineHallData : IOnlinePlayerData, IPlayerData
{
	private readonly PlayerDetails PlayerDetailsInternal;

	private List<PersonalCardData> _cardUnlockList = new List<PersonalCardData>();

	private int CurUsingCardIdInternal;

	private double RefuseTimestampInternal;

	public int CurUsingCardId => CurUsingCardIdInternal;

	public List<PersonalCardData> CardUnlockList => _cardUnlockList;

	public double ApplyTimeLeftTime => RefuseTimestampInternal - TimeUtil.Instance.GetServerTime();

	public int PlayerId => PlayerDetailsInternal.PlayerId;

	public int HeadId => PlayerDetailsInternal.HeadId;

	public int Level => PlayerDetailsInternal.Level;

	public int PlayerCount => PlayerDetailsInternal.TeamMemberCount;

	public int WorldLevel => PlayerDetailsInternal.CurWorldLevel;

	public string Name => PlayerDetailsInternal.Name;

	public string PlayerName => PlayerDetailsInternal.Name;

	public string Signature => PlayerDetailsInternal.Signature;

	public int PlayerCard => PlayerDetailsInternal.CurCard;

	public int PlayerTitleId => PlayerDetailsInternal.PlayerTitleId;

	public int PlayerTitleStarLevel => PlayerDetailsInternal.PlayerTitleExtraParam;

	public int Sex => PlayerDetailsInternal.Sex;

	public PlayerDetails PlayerDetails => PlayerDetailsInternal;

	public int PlayerOriginWorldLevel => PlayerDetailsInternal.OriginWorldLevel;

	public bool Deactivation => PlayerDetailsInternal.Deactivation;

	public long PlayerLastOfflineTime => PlayerDetailsInternal.LastOfflineTime;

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

	public OnlineHallData(PlayerDetails playerDetails)
	{
		PlayerDetailsInternal = playerDetails;
		foreach (int cardShow in playerDetails.CardShowList)
		{
			CardUnlockList.Add(new PersonalCardData(cardShow, isRead: true, isUnLock: true));
		}
		CurUsingCardIdInternal = playerDetails.CurCard;
	}

	public void SetApplyTime(double time)
	{
		if (!(time <= 0.0))
		{
			RefuseTimestampInternal = time;
		}
	}

	public bool GetIfCanShowInHallList(Dictionary<string, bool>? blockMap = null)
	{
		if (KuroSdkController.Instance.PlayOnly() && ThirdAvoidId == "")
		{
			return false;
		}
		if (blockMap != null)
		{
			return !blockMap.ContainsKey(ThirdAvoidId);
		}
		return true;
	}
}
