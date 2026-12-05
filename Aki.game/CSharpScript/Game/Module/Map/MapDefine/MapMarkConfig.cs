using Aki.Config;

namespace CSharpScript.Game.Module.Map.MapDefine;

public class MapMarkConfig(MapMark config) : IMarkConfig
{
	private MapMark _config = config;

	public MapMark Raw
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _config;
		}
	}

	public int MarkId => _config.MarkId;

	public int TrackHudEnable => _config.TrackHudEnable;

	public float TrackAutoCancelDistance => _config.TrackAutoCancelDistance;

	public int? RelativeId => _config.RelativeId;

	public int? RelativeDungeonId => _config.RelativeDungeonId;

	public EMarkRelativeType? RelativeType => (EMarkRelativeType)_config.RelativeType;

	public EMarkRelativeSubType? RelativeSubType => (EMarkRelativeSubType)_config.RelativeSubType;

	public int? FogHide => _config.FogHide;

	public int AssociatedGameplayMarksLength => _config.AssociatedGameplayMarksLength;

	public int AssociatedGameplayMarks(int index)
	{
		return _config.AssociatedGameplayMarks(index);
	}
}
