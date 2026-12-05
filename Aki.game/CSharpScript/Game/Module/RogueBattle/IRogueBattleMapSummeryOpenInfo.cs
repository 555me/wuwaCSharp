using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.RogueBattle;

public interface IRogueBattleMapSummeryOpenInfo
{
	EUiTabViewName TabName { get; set; }

	int? FetterId { get; set; }
}
