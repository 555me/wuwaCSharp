namespace CSharpScript.Game.LevelGamePlay.Hourglass;

public interface IQteHourglassCompletedQteInfo
{
	int HandleId { get; set; }

	int QteId { get; set; }

	bool IsSuccess { get; set; }

	bool IsFail { get; set; }

	Vector? StartPos { get; set; }
}
