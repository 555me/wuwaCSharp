using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi;

public interface IBattleUiHoverTipsD
{
	string TitleKey { get; set; }

	Nullable TitleColor { get; set; }

	string? SubTitleKey { get; set; }

	IMediumItemGridBase ItemInfo { get; set; }

	List<IBattleUiHoverTipsDescInfo> DescInfoList { get; set; }

	string? DescTitleKey { get; set; }
}
