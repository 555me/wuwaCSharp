using Aki.Config;
using CSharpScript.Game.Module.PhoneMessage;

public class PhoneMsgCharmItemData
{
	public int CharmId;

	public bool IsSelected;

	public bool IsUsing;

	public bool IsUnlocked;

	public ChatCharm GetConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return PhoneMsgConfig.Instance.GetChatCharmConfig(CharmId).Value;
	}

	public bool IsHasRedDot()
	{
		return PhoneMsgModel.Instance.IsChatShowHasRedDotById(CharmId);
	}
}
