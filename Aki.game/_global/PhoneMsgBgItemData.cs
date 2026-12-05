using Aki.Config;
using CSharpScript.Game.Module.PhoneMessage;

public class PhoneMsgBgItemData
{
	public int BgId;

	public bool IsSelected;

	public bool IsUsing;

	public bool IsUnlocked;

	public ChatBg GetConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return PhoneMsgConfig.Instance.GetChatBgConfig(BgId).Value;
	}

	public bool IsHasRedDot()
	{
		return PhoneMsgModel.Instance.IsChatShowHasRedDotById(BgId);
	}
}
