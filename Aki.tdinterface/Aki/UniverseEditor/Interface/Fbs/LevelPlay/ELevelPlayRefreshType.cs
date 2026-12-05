namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public enum ELevelPlayRefreshType : byte
{
	None,
	Completed,
	ChildDestroy,
	ChildDestroyOrAwarded,
	FixedDateTime,
	CustomRefresh,
	CustomOnlineRefresh
}
