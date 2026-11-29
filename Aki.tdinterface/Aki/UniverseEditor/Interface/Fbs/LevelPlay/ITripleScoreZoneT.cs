namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ITripleScoreZoneT
{
	public EDartboardZoneType Type { get; set; }

	public int Score { get; set; }

	public byte NullMask { get; set; }

	public ITripleScoreZoneT()
	{
		Type = EDartboardZoneType.CenterBull;
		Score = 0;
		NullMask = 0;
	}
}
