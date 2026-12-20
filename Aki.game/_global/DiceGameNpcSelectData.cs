using System;

internal readonly record struct DiceGameNpcSelectData(int ActivityId, DiceGameNpcSnapshot Npc, bool Selected, Action OnClick);
