using System;
using Aki.Config;

internal readonly record struct DiceGameBossRowData(int ActivityId, DiceGameNpc Config, DiceGameNpcDungeonSnapshot? Easy, Nullable Group, bool RankLocked);
