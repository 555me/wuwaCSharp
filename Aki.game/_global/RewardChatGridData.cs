using System;

public class RewardChatGridData : MultiTemplateGridDataBase<PhoneMsgChatData, RewardChatItem>
{
	public Action? OnRewardClick;

	public RewardChatGridData(PhoneMsgChatData data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 5;
	}

	public override RewardChatItem CreateProxy()
	{
		return new RewardChatItem
		{
			OnRewardClick = OnRewardClick
		};
	}
}
