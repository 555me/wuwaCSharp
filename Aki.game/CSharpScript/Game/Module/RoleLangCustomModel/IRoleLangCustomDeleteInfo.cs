using System;

namespace CSharpScript.Game.Module.RoleLangCustomModel;

public interface IRoleLangCustomDeleteInfo
{
	int RoleId { get; set; }

	Action RefreshCallback { get; set; }

	Action CloseCallback { get; set; }
}
