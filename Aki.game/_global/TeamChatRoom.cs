public class TeamChatRoom : TeamChatRoomBase
{
	public TeamChatRoom(int configId)
		: base(EChatRoomType.Team, configId)
	{
	}

	public override int GetUniqueId()
	{
		return 2;
	}
}
