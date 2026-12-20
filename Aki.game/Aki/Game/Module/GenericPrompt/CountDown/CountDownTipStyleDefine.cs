using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace Aki.Game.Module.GenericPrompt.CountDown;

public static class CountDownTipStyleDefine
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<ECountDownTipStyle, CountDownTipStyleDef> Styles = new Dictionary<ECountDownTipStyle, CountDownTipStyleDef>
	{
		[ECountDownTipStyle.UnopenedAreaWarning] = new CountDownTipStyleDef
		{
			ViewName = EUiViewName.UnOpenedAreaCountDownFloatTips,
			ExtraResourceId = null
		},
		[ECountDownTipStyle.MechaScorePrepare] = new CountDownTipStyleDef
		{
			ViewName = EUiViewName.MechaScorePrepareCountDownFloatTips,
			ExtraResourceId = null
		}
	};

	public static CountDownTipStyleDef? Get(ECountDownTipStyle style)
	{
		return Styles.GetValueOrDefault(style);
	}
}
