using Aki.Config;

namespace CSharpScript.Game.Module.Map.MapDefine;

public class DynamicMapMarkConfig(DynamicMapMark config) : IMarkConfig
{
	public DynamicMapMark Raw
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

	public int? RelativeId => config.RelativeId;

	public int? RelativeDungeonId => config.RelativeDungeonId;

	public EMarkRelativeType? RelativeType => (EMarkRelativeType)config.RelativeType;

	public EMarkRelativeSubType? RelativeSubType => (EMarkRelativeSubType)config.RelativeSubType;

	public int? FogHide => config.FogHide;

	public int AssociatedGameplayMarksLength => 0;

	public int AssociatedGameplayMarks(int index)
	{
		return 0;
	}
}
