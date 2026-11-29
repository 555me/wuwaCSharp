using UnrealEngine;

namespace CSharpScript.Launcher.BaseConfig;

public static class BaseDefine
{
	public const int TRYLIMIT = 10;

	public const string USESDK = "1";

	public const string SDKON = "sdkon";

	public const string SDKOFF = "sdkoff";

	public const string EDITOR = "editor";

	public const string PACK = "pack";

	public const bool TESTCDNON = false;

	public const string TESTNOTICEURL = "";

	public static string GetPublicConfigPath()
	{
		return UBlueprintPathsLibrary.ProjectConfigDir() + "/Kuro/KuroPublicConfig.ini";
	}

	public static string GetLocalGameDataPath()
	{
		return UBlueprintPathsLibrary.ProjectConfigDir() + "../Saved/SaveGames/AkiSaveGame.conf";
	}
}
