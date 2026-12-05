using System;

namespace CSharpScript.Launcher.LogUpload;

public class LoginModel : ILoginModel
{
	public Func<string?> GetSdkLoginConfigUid { get; set; }
}
