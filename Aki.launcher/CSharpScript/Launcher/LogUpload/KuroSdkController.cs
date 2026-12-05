using System;

namespace CSharpScript.Launcher.LogUpload;

public class KuroSdkController : IKuroSdkController
{
	public Func<bool> CanUseSdk { get; set; }
}
