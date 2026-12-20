using System;
using Aki.Protocol;

internal readonly record struct DiceGameMapModeData(int ActivityId, int PlayerRankLevel, DiceGameNpcDungeonSnapshot Challenge, bool Selected, bool ShowLine, Action<DiceGameChallengeType> OnClick);
