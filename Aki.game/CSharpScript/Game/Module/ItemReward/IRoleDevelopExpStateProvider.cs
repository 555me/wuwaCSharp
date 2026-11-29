using System;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;

namespace CSharpScript.Game.Module.ItemReward;

public interface IRoleDevelopExpStateProvider
{
	Func<int, EItemRequirementState?>? GetExpItemRequirementState { get; set; }
}
