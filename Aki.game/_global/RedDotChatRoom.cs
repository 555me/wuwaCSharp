using CSharpScript.Game.Common.Event;

public class RedDotChatRoom : RedDotBase
{
	protected override bool OnCheck(int uId = 0)
	{
		ChatRoom chatRoom = null;
		return (uId switch
		{
			2 => (ChatRoom)ChatModel.Instance.GetTeamChatRoom(), 
			3 => ChatModel.Instance.GetWorldChatRoom(), 
			_ => ChatModel.Instance.GetPrivateChatRoom(uId), 
		})?.GetIsShowRedDot() ?? false;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnRefreshChatRoomRedDot, EventCheckWithUid);
		EventSystem.Instance.Add<int>(EEventName.OnRemoveFriend, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnRefreshChatRoomRedDot, EventCheckWithUid);
		EventSystem.Instance.Remove<int>(EEventName.OnRemoveFriend, EventCheckWithUid);
	}
}
