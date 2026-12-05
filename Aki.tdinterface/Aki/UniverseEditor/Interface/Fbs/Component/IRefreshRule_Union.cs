namespace Aki.UniverseEditor.Interface.Fbs.Component;

public enum IRefreshRule_Union : byte
{
	NONE,
	IRefreshRule,
	ICdRefreshRule,
	IFixedDateTimeRefreshRule,
	IRandomNpcRule
}
