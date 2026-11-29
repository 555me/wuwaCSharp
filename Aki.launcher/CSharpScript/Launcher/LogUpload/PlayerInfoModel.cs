using System;

namespace CSharpScript.Launcher.LogUpload;

public class PlayerInfoModel : IPlayerInfoModel
{
	public Func<int?> GetId { get; set; }
}
