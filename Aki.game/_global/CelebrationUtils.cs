public class CelebrationUtils
{
	public static string GetActivityLogo()
	{
		if (LanguageSystem.Instance.PackageLanguage == "zh-Hans")
		{
			return "/Game/Aki/UI/UIResources/UiActivity/Image/WelfareB/T_ActivityWelfareBIcon.T_ActivityWelfareBIcon";
		}
		return "/Game/Aki/UI/UIResources/UiActivity/Image/WelfareB/T_ActivityWelfareBIconE.T_ActivityWelfareBIconE";
	}
}
