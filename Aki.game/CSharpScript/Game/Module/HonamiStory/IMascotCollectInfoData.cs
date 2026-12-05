using System.Collections.Generic;

namespace CSharpScript.Game.Module.HonamiStory;

public interface IMascotCollectInfoData
{
	HonamiStoryAreaData AreaData { get; set; }

	List<HonamiStoryMascotData> MascotDataList { get; set; }
}
