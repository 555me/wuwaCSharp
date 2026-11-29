using System;

namespace CSharpScript.Launcher.LogUpload;

public interface ILocalStorage
{
	Func<int?> GetRecentlyLoginUid { get; set; }
}
