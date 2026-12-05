public class ActivityChatGridData : MultiTemplateGridDataBase<PhoneMsgChatData, ActivityChatItem>
{
	public ActivityChatGridData(PhoneMsgChatData data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 7;
	}

	public override ActivityChatItem CreateProxy()
	{
		return new ActivityChatItem();
	}
}
