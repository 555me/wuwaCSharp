using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum EStopNewMoveWithSplineType
{
	StopAtCurrentPos,
	StopAtStartPoint,
	StopAtEndPoint,
	StopAtTargetPoint
}
