namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public enum IVisibleCondition_Union : byte
{
	NONE,
	IVisibleCondition,
	IWeather,
	ITimePeriod,
	IPreQuest,
	IPreChildQuest,
	IClock,
	ICompareVar,
	ITargetEntityInvisible,
	ISeasonAndWeather
}
