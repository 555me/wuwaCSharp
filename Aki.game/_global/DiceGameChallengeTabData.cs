using System;

internal readonly record struct DiceGameChallengeTabData(int ActivityId, int RankLevel, DiceGameNpcDungeonSnapshot Challenge, bool Selected, Action OnClick);
