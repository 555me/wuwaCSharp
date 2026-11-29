namespace CSharpScript.Game.LevelGamePlay.Hourglass;

public class QteHourglassCompletedQteInfo : IQteHourglassCompletedQteInfo
{
	public required int HandleId { get; set; }

	public required int QteId { get; set; }

	public required bool IsSuccess { get; set; }

	public required bool IsFail { get; set; }

	public Vector? StartPos { get; set; }
}
