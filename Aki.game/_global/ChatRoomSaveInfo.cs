using System.Collections.Generic;

public class ChatRoomSaveInfo : IChatRoomSaveInfo
{
	public List<IChatRowSaveInfo> ChatRows { get; set; }
}
