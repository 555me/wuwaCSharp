using Aki.Config;

namespace CSharpScript.Game.Module.SolarSchool;

public readonly struct SolarSchoolRoleTalkInfo(SolarSchoolRoleSpine spine, int specialBehaviorId)
{
	public readonly string TextKey = spine.TextKey ?? string.Empty;

	public readonly string? AudioId = spine.AudioId;

	public readonly int AnimationId = spine.AnimationId;

	public readonly int RoleSpineId = spine.Id;

	public readonly int SpecialBehaviorId = specialBehaviorId;
}
