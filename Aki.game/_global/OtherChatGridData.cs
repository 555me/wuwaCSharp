using System;

public class OtherChatGridData : MultiTemplateGridDataBase<PhoneMsgChatData, PhoneMsgOtherChatItem>
{
	public Action<int>? OnItemClickDelegate;

	public OtherChatGridData(PhoneMsgChatData data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override PhoneMsgOtherChatItem CreateProxy()
	{
		return new PhoneMsgOtherChatItem
		{
			OnItemClickDelegate = OnItemClickDelegate
		};
	}
}
