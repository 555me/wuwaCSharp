using System;

namespace CSharpScript.Launcher.LogUpload;

public interface IPlayerInfoModel
{
	Func<int?> GetId { get; set; }
}
