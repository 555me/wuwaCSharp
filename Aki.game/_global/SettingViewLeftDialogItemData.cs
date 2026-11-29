using System;

public class SettingViewLeftDialogItemData : MultiTemplateGridDataBase<PhoneMsgDialogItemData, PhoneMsgDialogItem>
{
	public Action<int, PhoneMsgDialogItemData>? OnToggleCallBack;

	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override PhoneMsgDialogItem CreateProxy()
	{
		return new PhoneMsgDialogItem
		{
			OnToggleCallBack = OnToggleCallBack
		};
	}

	public SettingViewLeftDialogItemData(PhoneMsgDialogItemData dialogData)
	{
		Data = dialogData;
	}

	public int GetDialogId()
	{
		return Data.DialogId;
	}
}
