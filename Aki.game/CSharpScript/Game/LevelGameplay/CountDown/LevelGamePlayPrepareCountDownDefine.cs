using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.CountDown;

public static class LevelGamePlayPrepareCountDownDefine
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ECountDownUiStyle, string> countDownUiStyleToResourceId = new Dictionary<ECountDownUiStyle, string> { [(ECountDownUiStyle)2] = "MotorFightCountDown" };
}
