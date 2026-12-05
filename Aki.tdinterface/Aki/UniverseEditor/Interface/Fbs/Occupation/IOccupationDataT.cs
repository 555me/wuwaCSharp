using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class IOccupationDataT
{
	public List<string> Npc { get; set; }

	public List<IOccupationExportConfigT> NpcConfig { get; set; }

	public List<string> Area { get; set; }

	public List<IAreaExportDataT> AreaConfig { get; set; }

	public List<ISilentAreaExportDataT> SilentArea { get; set; }

	public string ScreenResource { get; set; }

	public string TimeOccupation { get; set; }

	public string ClosedSegmentOccupation { get; set; }

	public List<string> ClosedSegments { get; set; }

	public List<string> SeasonRotation { get; set; }

	public IOccupationDataT()
	{
		Npc = null;
		NpcConfig = null;
		Area = null;
		AreaConfig = null;
		SilentArea = null;
		ScreenResource = null;
		TimeOccupation = null;
		ClosedSegmentOccupation = null;
		ClosedSegments = null;
		SeasonRotation = null;
	}
}
