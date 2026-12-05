using System;

namespace CSharpScript.Game.Module.RoleLangCustomModel;

public class RoleLangCustomDeleteInfo : IRoleLangCustomDeleteInfo
{
	public int RoleId { get; set; }

	public Action RefreshCallback { get; set; }

	public Action CloseCallback { get; set; }
}
