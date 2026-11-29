namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public enum TVisibleCondition : byte
{
	NONE,
	IClock,
	ICompareVar,
	IPreChildQuest,
	IPreQuest,
	ISeasonAndWeather,
	ITargetEntityInvisible,
	ITimePeriod,
	IWeather
}
