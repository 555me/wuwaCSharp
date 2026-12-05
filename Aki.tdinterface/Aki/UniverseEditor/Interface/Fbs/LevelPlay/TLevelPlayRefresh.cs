namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public enum TLevelPlayRefresh : byte
{
	NONE,
	IChildDestroyOrAwardedRefresh,
	IChildDestroyRefresh,
	ICompletedRefresh,
	ICustomOnlineRefresh,
	ICustomRefresh,
	IFixedDateTimeRefresh,
	INoneRefresh
}
