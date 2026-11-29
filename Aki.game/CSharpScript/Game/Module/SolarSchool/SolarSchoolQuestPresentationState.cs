namespace CSharpScript.Game.Module.SolarSchool;

public readonly record struct SolarSchoolQuestPresentationState(int QuestId, bool IsShowing, bool IsExpired, bool InShowTime, bool IsUnlocked, bool FirstShowCompleted, bool FirstUnlockCompleted);
