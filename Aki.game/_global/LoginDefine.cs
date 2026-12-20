public class LoginDefine
{
	public enum EAccountLoginMode
	{
		NewAccount,
		CopyAccount,
		CopyAccountQuickFormation
	}

	public enum ELoginStatus
	{
		Init,
		LoginViewOpen,
		SdkViewOpen,
		SdkLoginSuccecc,
		SdkLoginFail,
		LoginHttp,
		LoginHttpRet,
		ConvGate,
		ConvRet,
		ProtoKeyReq,
		ProtoKeyRet,
		LoginReq,
		LoginRet,
		CreateReq,
		CreateRet,
		EnterGameReq,
		EnterGameRet,
		PatchVerifyFail,
		SDKLoginBefore,
		SDKLoginAfter,
		KcpTimeoutFallback
	}

	public enum ELoginSex
	{
		Girl,
		Boy
	}

	public enum ECleanFailCountWay
	{
		LoginSuccess,
		RefreshTime,
		TestLogin
	}

	public enum ESdkLoginCode
	{
		LoginFailed,
		LoginSuccess,
		FirstLogin
	}

	public enum ESdkLoginState
	{
		Logout,
		Login,
		LoggingIn
	}

	public const string DEFAULTPORT = "5500";
}
