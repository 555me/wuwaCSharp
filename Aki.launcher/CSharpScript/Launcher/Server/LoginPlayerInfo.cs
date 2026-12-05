using System.Collections.Generic;

namespace CSharpScript.Launcher.Server;

public class LoginPlayerInfo
{
	public int Code;

	public int SdkLoginCode;

	public string UserId = "";

	public List<UserRegionInfo>? UserInfos;

	public string RecommendRegion = "";
}
