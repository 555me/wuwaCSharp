namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDoubleScoreZoneT
{
	public EDartboardZoneType Type { get; set; }

	public int Score { get; set; }

	public byte NullMask { get; set; }

	public IDoubleScoreZoneT()
	{
		Type = EDartboardZoneType.CenterBull;
		Score = 0;
		NullMask = 0;
	}
}
