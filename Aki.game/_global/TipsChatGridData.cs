public class TipsChatGridData : MultiTemplateGridDataBase<PhoneMsgChatData, TipsChatItem>
{
	public TipsChatGridData(PhoneMsgChatData data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 2;
	}

	public override TipsChatItem CreateProxy()
	{
		return new TipsChatItem();
	}
}
