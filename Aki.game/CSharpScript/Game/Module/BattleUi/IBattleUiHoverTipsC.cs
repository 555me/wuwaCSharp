using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi;

public interface IBattleUiHoverTipsC
{
	string TitleKey { get; set; }

	List<IBattleUiHoverTipsDescInfoC> DescInfoList { get; set; }
}
