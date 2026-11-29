using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiHoverTipsC : IBattleUiHoverTipsC
{
	public string TitleKey { get; set; }

	public List<IBattleUiHoverTipsDescInfoC> DescInfoList { get; set; }
}
