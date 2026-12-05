using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;

namespace CSharpScript.Launcher;

public class LauncherProcedure
{
	public static void Init()
	{
	}

	public static void Destroy()
	{
		AppLinks.Instance.Destroy();
		LauncherAudio.Instance.Destroy();
		PakKeyUpdate.Instance.Destroy();
	}
}
