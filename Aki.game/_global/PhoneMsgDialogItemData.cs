using Aki.Config;
using CSharpScript.Game.Module.PhoneMessage;

public class PhoneMsgDialogItemData
{
	public int DialogId;

	public bool IsSelected;

	public bool IsUsing;

	public bool IsUnlocked;

	public ChatDialog GetConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return PhoneMsgConfig.Instance.GetChatDialogConfig(DialogId).Value;
	}

	public bool IsHasRedDot()
	{
		return PhoneMsgModel.Instance.IsChatShowHasRedDotById(DialogId);
	}
}
