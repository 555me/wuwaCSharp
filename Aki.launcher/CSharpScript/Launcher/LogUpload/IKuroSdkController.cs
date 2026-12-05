using System;

namespace CSharpScript.Launcher.LogUpload;

public interface IKuroSdkController
{
	Func<bool> CanUseSdk { get; set; }
}
