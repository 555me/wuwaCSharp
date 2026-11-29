using Aki.Config;
using CSharpScript.Game.Module.PhoneMessage;

public class PhoneMsgThemeItemData
{
	public int ThemeId;

	public bool IsSelected;

	public bool IsUsing;

	public bool IsUnlocked;

	public ChatTheme GetConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return PhoneMsgConfig.Instance.GetChatThemeConfig(ThemeId).Value;
	}

	public bool IsHasRedDot()
	{
		return PhoneMsgModel.Instance.IsChatShowHasRedDotById(ThemeId);
	}
}
