using System;

namespace CSharpScript.Launcher.LogUpload;

public interface ILoginModel
{
	Func<string?> GetSdkLoginConfigUid { get; set; }
}
