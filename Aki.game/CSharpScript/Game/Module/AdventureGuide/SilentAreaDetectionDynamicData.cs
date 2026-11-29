namespace CSharpScript.Game.Module.AdventureGuide;

public class SilentAreaDetectionDynamicData : ISilentAreaDetectionDynamicData
{
	public bool IsShow { get; set; }

	public int DangerType { get; set; }

	public SilentAreaDetectionRecord SilentAreaDetectionData { get; set; }

	public ISilentAreaTitleData? SilentAreaTitleData { get; set; }
}
