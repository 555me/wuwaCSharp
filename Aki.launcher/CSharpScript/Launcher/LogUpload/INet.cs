using System;

namespace CSharpScript.Launcher.LogUpload;

public interface INet
{
	Func<bool> IsServerConnected { get; set; }
}
