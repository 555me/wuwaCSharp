using System;

namespace CSharpScript.Launcher.LogUpload;

public class LocalStorage : ILocalStorage
{
	public Func<int?> GetRecentlyLoginUid { get; set; }
}
