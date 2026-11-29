using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Formation;

public class PinballFormationSelectRoleViewData : IPinballFormationSelectRoleViewData
{
	public List<int> RoleList { get; set; } = new List<int>();

	public List<int> RecommendRoleList { get; set; } = new List<int>();

	public Action<List<int>> OnConfirm { get; set; }

	public int? OpenRole { get; set; }
}
