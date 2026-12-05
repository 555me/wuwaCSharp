using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolLocalStorageData
{
	public Dictionary<int, SolarSchoolActivityLocalData> Activities { get; set; } = new Dictionary<int, SolarSchoolActivityLocalData>();

	public Dictionary<int, SolarSchoolRedDotLocalData> RedDots { get; set; } = new Dictionary<int, SolarSchoolRedDotLocalData>();
}
