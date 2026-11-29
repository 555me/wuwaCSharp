namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum IStopNewMoveWithSplineType_Union : byte
{
	NONE,
	IStopNewMoveWithSplineType,
	IStopNewMoveWithSplineAtCurrentPos,
	IStopNewMoveWithSplineAtStartPoint,
	IStopNewMoveWithSplineAtEndPoint,
	IStopNewMoveWithSplineAtTargetPoint
}
