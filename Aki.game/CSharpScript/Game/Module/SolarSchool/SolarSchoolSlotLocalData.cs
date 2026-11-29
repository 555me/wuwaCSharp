using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolSlotLocalData
{
	public Dictionary<ESolarSchoolLocalRecordType, HashSet<int>> Records { get; set; } = new Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>();
}
