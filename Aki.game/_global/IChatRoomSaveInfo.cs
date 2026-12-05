using System.Collections.Generic;

public interface IChatRoomSaveInfo
{
	List<IChatRowSaveInfo> ChatRows { get; set; }
}
