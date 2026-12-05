using System;

public class ChatPartnerTabItemData
{
	public int ChatPartnerId;

	public Action<int>? OnClickPartner;

	public Action<int, TogChatTalkItem>? OnClickChatItem;

	public Func<int, bool>? IsExpandedProvider;

	public Func<int, bool>? IsSelectedPartnerProvider;

	public Func<int>? SelectedShortMsgIdProvider;

	public ChatPartnerTabItemData(int chatPartnerId)
	{
		ChatPartnerId = chatPartnerId;
	}
}
