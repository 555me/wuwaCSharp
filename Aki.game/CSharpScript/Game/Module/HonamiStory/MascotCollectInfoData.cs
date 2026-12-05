using System.Collections.Generic;

namespace CSharpScript.Game.Module.HonamiStory;

public class MascotCollectInfoData : IMascotCollectInfoData
{
	public HonamiStoryAreaData AreaData { get; set; }

	public List<HonamiStoryMascotData> MascotDataList { get; set; } = new List<HonamiStoryMascotData>();
}
