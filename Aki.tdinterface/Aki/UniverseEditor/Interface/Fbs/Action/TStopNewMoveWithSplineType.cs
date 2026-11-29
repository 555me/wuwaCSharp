namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum TStopNewMoveWithSplineType : byte
{
	NONE,
	IStopNewMoveWithSplineAtCurrentPos,
	IStopNewMoveWithSplineAtEndPoint,
	IStopNewMoveWithSplineAtStartPoint,
	IStopNewMoveWithSplineAtTargetPoint
}
