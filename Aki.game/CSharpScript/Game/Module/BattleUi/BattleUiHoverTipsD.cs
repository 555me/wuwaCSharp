using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiHoverTipsD : IBattleUiHoverTipsD
{
	public string TitleKey { get; set; }

	public Nullable TitleColor { get; set; }

	public string? SubTitleKey { get; set; }

	public IMediumItemGridBase ItemInfo { get; set; }

	public List<IBattleUiHoverTipsDescInfo> DescInfoList { get; set; }

	public string? DescTitleKey { get; set; }
}
