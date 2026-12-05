namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public enum ILevelPlayRefresh_Union : byte
{
	NONE,
	ILevelPlayRefresh,
	INoneRefresh,
	ICompletedRefresh,
	IChildDestroyRefresh,
	IChildDestroyOrAwardedRefresh,
	IFixedDateTimeRefresh,
	ICustomRefresh,
	ICustomOnlineRefresh
}
