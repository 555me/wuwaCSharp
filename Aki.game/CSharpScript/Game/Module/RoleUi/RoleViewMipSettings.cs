namespace CSharpScript.Game.Module.RoleUi;

public class RoleViewMipSettings
{
	private static bool EnableMipRequest()
	{
		return true;
	}

	public static bool IsMipRequestEnabled()
	{
		return EnableMipRequest();
	}
}
