using System;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;

namespace CSharpScript.Game.Module.ItemReward;

public class RoleDevelopExpStateProvider : IRoleDevelopExpStateProvider
{
	public Func<int, EItemRequirementState?>? GetExpItemRequirementState { get; set; }
}
