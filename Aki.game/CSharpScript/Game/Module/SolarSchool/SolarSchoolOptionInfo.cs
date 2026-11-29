using Aki.Config;

namespace CSharpScript.Game.Module.SolarSchool;

public readonly struct SolarSchoolOptionInfo(SolarSchoolOptions row, bool canClick)
{
	public readonly SolarSchoolOptions Row = row;

	public readonly bool CanClick = canClick;
}
