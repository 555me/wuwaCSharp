public class PrivateChatRoom : ChatRoom
{
	private readonly int TargetPlayerId;

	public PrivateChatRoom(int targetPlayerId, int configId)
		: base(EChatRoomType.Private, configId)
	{
		TargetPlayerId = targetPlayerId;
	}

	public FriendData GetFriendData()
	{
		return FriendModel.Instance.GetFriendById(TargetPlayerId);
	}

	public int GetTargetPlayerId()
	{
		return TargetPlayerId;
	}

	public override int GetUniqueId()
	{
		return TargetPlayerId;
	}

	public string GetPlayerName()
	{
		return GetFriendData()?.PlayerName ?? "";
	}

	public string GetPlayerRemarks()
	{
		return GetFriendData()?.FriendRemark ?? "";
	}

	public bool IsOnline()
	{
		return GetFriendData()?.PlayerIsOnline ?? false;
	}

	public string GetThirdPartyUserId()
	{
		return GetFriendData()?.GetSdkUserId() ?? "";
	}

	public string? GetThirdPartyOnlineId()
	{
		return GetFriendData()?.GetSdkOnlineId();
	}

	public bool CanChat()
	{
		FriendModel instance = FriendModel.Instance;
		if (instance.HasBlockedPlayer(TargetPlayerId))
		{
			return false;
		}
		if (!instance.HasFriend(TargetPlayerId))
		{
			return false;
		}
		return true;
	}
}
