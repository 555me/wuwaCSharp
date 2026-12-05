using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.Hourglass;

public class HourglassOpenParam : IHourglassOpenParam
{
	public required IQteHourglass Config { get; set; }

	public bool? AutoStartQte { get; set; }
}
