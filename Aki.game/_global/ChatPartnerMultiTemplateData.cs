public class ChatPartnerMultiTemplateData : MultiTemplateGridDataBase<ChatPartnerTabItemData, TogChatPartner>
{
	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override TogChatPartner CreateProxy()
	{
		return new TogChatPartner();
	}
}
