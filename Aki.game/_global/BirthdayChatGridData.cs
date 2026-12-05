public class BirthdayChatGridData : MultiTemplateGridDataBase<PhoneMsgChatData, BirthdayChatItem>
{
	public BirthdayChatGridData(PhoneMsgChatData data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 4;
	}

	public override BirthdayChatItem CreateProxy()
	{
		return new BirthdayChatItem();
	}
}
