using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolRedDotLocalData
{
	public bool GoEntranceRedDotConsumed { get; set; }

	public HashSet<int> ViewedGalleryIds { get; set; } = new HashSet<int>();

	public HashSet<int> TabAckedGalleryIds { get; set; } = new HashSet<int>();
}
