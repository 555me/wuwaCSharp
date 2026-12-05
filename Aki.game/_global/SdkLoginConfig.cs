using System;

public class SdkLoginConfig
{
	public string Uid = string.Empty;

	public string UserName = string.Empty;

	public string Token = string.Empty;

	public SdkLoginConfig(string uId = "", string userName = "", string token = "")
	{
		Uid = uId;
		UserName = userName;
		Token = token;
	}

	public string GetLoginUserNameWithUriEncode()
	{
		return Uri.EscapeDataString(UserName);
	}
}
