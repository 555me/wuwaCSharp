namespace CSharpScript.Game.Module.AdventureGuide;

public interface ISilentAreaDetectionDynamicData
{
	bool IsShow { get; set; }

	int DangerType { get; set; }

	SilentAreaDetectionRecord SilentAreaDetectionData { get; set; }

	ISilentAreaTitleData? SilentAreaTitleData { get; set; }
}
