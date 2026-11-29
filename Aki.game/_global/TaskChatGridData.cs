public class TaskChatGridData : MultiTemplateGridDataBase<PhoneMsgChatData, TaskChatItem>
{
	public TaskChatGridData(PhoneMsgChatData data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 3;
	}

	public override TaskChatItem CreateProxy()
	{
		return new TaskChatItem();
	}
}
