namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum IMoveSceneItemType_Union : byte
{
	NONE,
	IMoveSceneItemType,
	IMoveToPoint,
	ICycleMoveToPoints,
	IMoveToRelativePosition,
	IMoveToEntity,
	IMoveLimitedByDirection
}
