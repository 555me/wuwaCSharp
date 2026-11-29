using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Formation;

public interface IPinballFormationSelectRoleViewData
{
	List<int> RoleList { get; set; }

	List<int> RecommendRoleList { get; set; }

	Action<List<int>> OnConfirm { get; set; }

	int? OpenRole { get; set; }
}
