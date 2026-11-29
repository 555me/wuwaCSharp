public class EndLineChatGridData : MultiTemplateGridDataBase<bool, EndLineChatItem>
{
	public EndLineChatGridData(bool data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 6;
	}

	public override EndLineChatItem CreateProxy()
	{
		return new EndLineChatItem();
	}
}
