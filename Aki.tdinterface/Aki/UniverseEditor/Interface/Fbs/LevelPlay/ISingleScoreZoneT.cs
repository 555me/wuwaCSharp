namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ISingleScoreZoneT
{
	public EDartboardZoneType Type { get; set; }

	public int Score { get; set; }

	public byte NullMask { get; set; }

	public ISingleScoreZoneT()
	{
		Type = EDartboardZoneType.CenterBull;
		Score = 0;
		NullMask = 0;
	}
}
