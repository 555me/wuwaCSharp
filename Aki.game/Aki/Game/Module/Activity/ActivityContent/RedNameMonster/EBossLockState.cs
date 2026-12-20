using System;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster;

[Flags]
public enum EBossLockState
{
	None = 0,
	BattleCountNotEnough = 1,
	PreviousStageNotCleared = 2
}
