using System;

namespace CSharpScript.Launcher.LogUpload;

public class Net : INet
{
	public Func<bool> IsServerConnected { get; set; }
}
