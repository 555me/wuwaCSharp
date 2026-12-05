using System;

public class SettingViewLeftCharmItemData : MultiTemplateGridDataBase<PhoneMsgCharmItemData, PhoneMsgCharmItem>
{
	public int Index;

	public Action<int, PhoneMsgCharmItemData>? OnToggleCallBack;

	public override int GetTemplateIndex()
	{
		return 3;
	}

	public override PhoneMsgCharmItem CreateProxy()
	{
		return new PhoneMsgCharmItem
		{
			OnToggleCallBack = OnToggleCallBack
		};
	}

	public SettingViewLeftCharmItemData(PhoneMsgCharmItemData charmData)
	{
		Data = charmData;
	}

	public int GetCharmId()
	{
		return Data.CharmId;
	}
}
