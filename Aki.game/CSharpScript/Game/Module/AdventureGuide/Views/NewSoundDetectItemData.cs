using System.Collections.Generic;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

public class NewSoundDetectItemData
{
	public SoundAreaDetectionRecord? DetectRecordData;

	public List<int>? TracingList;

	public int? NightMareParam = 0;

	public int? JumpToGridId = 0;

	public double? JumpToGridSquenceStartTimeSecond = 0.0;
}
