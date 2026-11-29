namespace Aki.UniverseEditor.Interface.Fbs.Component;

public enum IAttachTiming_Union : byte
{
	NONE,
	IAttachTiming,
	IDefaultAttachTiming,
	IOnMoveWithSplineEndAttachTiming,
	IOnEntityStateChangeAttachTiming
}
