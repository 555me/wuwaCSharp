using System.Collections.Generic;
using CSharpScript.Core.Common;

public class LoginPlayerInfo : JsonObjBase
{
	public int Code;

	public int SdkLoginCode;

	public string UserId = string.Empty;

	public List<UserRegionInfo>? UserInfos;

	public string RecommendRegion = string.Empty;
}
