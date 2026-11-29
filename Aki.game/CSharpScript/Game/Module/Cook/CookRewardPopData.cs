using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Cook;

public class CookRewardPopData : UiPopViewData
{
	public ECookPopType CookRewardPopType;

	public CookRewardPopData()
	{
		CookRewardPopType = ECookPopType.Unlock;
	}
}
