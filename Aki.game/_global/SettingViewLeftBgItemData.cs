using System;

public class SettingViewLeftBgItemData : MultiTemplateGridDataBase<PhoneMsgBgItemData, PhoneMsgBgItem>
{
	public int Index;

	public Action<int, PhoneMsgBgItemData>? OnToggleCallBack;

	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override PhoneMsgBgItem CreateProxy()
	{
		return new PhoneMsgBgItem
		{
			OnToggleCallBack = OnToggleCallBack
		};
	}

	public SettingViewLeftBgItemData(PhoneMsgBgItemData bgData)
	{
		Data = bgData;
	}

	public int GetBgId()
	{
		return Data.BgId;
	}
}
