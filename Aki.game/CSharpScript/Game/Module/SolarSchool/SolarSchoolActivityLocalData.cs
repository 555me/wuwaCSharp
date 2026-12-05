using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolActivityLocalData
{
	public Dictionary<int, SolarSchoolSlotLocalData> Slots { get; set; } = new Dictionary<int, SolarSchoolSlotLocalData>();
}
