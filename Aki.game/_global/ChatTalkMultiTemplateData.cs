public class ChatTalkMultiTemplateData : MultiTemplateGridDataBase<ChatTalkTabItemData, TogChatTalkItem>
{
	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override TogChatTalkItem CreateProxy()
	{
		return new TogChatTalkItem();
	}
}
