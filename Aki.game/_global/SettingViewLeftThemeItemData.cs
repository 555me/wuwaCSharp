using System;

public class SettingViewLeftThemeItemData : MultiTemplateGridDataBase<PhoneMsgThemeItemData, PhoneMsgThemeItem>
{
	public int Index;

	public Action<int, PhoneMsgThemeItemData>? OnToggleCallBack;

	public override int GetTemplateIndex()
	{
		return 2;
	}

	public override PhoneMsgThemeItem CreateProxy()
	{
		return new PhoneMsgThemeItem
		{
			OnToggleCallBack = OnToggleCallBack
		};
	}

	public SettingViewLeftThemeItemData(PhoneMsgThemeItemData themeData)
	{
		Data = themeData;
	}

	public int GetThemeId()
	{
		return Data.ThemeId;
	}
}
