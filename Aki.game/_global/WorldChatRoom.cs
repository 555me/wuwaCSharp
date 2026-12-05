public class WorldChatRoom : TeamChatRoomBase
{
	public WorldChatRoom(int configId)
		: base(EChatRoomType.World, configId)
	{
	}

	public override int GetUniqueId()
	{
		return 3;
	}
}
