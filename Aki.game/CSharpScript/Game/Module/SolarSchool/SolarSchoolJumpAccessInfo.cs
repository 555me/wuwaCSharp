namespace CSharpScript.Game.Module.SolarSchool;

public readonly struct SolarSchoolJumpAccessInfo(ESolarSchoolJumpAccess access, int param)
{
	public readonly ESolarSchoolJumpAccess Access = access;

	public readonly int Param = param;
}
