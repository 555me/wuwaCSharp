using Aki.Config;

namespace CSharpScript.Game.Module.Map.MapDefine;

public class TreasureBoxDetectorMarkConfig(TreasureBoxDetectorMark config) : IMarkConfig
{
	public TreasureBoxDetectorMark Raw
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return config;
		}
	}

	public int MarkId => config.MarkId;

	public int TrackHudEnable => config.TrackHudEnable;

	public float TrackAutoCancelDistance => config.TrackAutoCancelDistance;

	public int? RelativeId => null;

	public int? RelativeDungeonId => null;

	public EMarkRelativeType? RelativeType => null;

	public EMarkRelativeSubType? RelativeSubType => null;

	public int? FogHide => null;

	public int AssociatedGameplayMarksLength => 0;

	public int AssociatedGameplayMarks(int index)
	{
		return 0;
	}
}
