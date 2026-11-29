using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.Hourglass;

public interface IHourglassOpenParam
{
	IQteHourglass Config { get; set; }

	bool? AutoStartQte { get; set; }
}
