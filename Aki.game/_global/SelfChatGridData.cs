using System;

public class SelfChatGridData : MultiTemplateGridDataBase<PhoneMsgChatData, PhoneMsgSelfChatItem>
{
	public Action<int, int>? OnOptionItemClickDelegate;

	public Action<int>? OnItemClickDelegate;

	public SelfChatGridData(PhoneMsgChatData data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override PhoneMsgSelfChatItem CreateProxy()
	{
		return new PhoneMsgSelfChatItem
		{
			OnOptionItemClickDelegate = OnOptionItemClickDelegate,
			OnItemClickDelegate = OnItemClickDelegate
		};
	}
}
