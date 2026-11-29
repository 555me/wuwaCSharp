namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneItemNewSplineMoveTargetT
{
	public ENewSplineMoveTargetType Type { get; set; }

	public int EntityId { get; set; }

	public bool IsLookDir { get; set; }

	public byte NullMask { get; set; }

	public ISceneItemNewSplineMoveTargetT()
	{
		Type = ENewSplineMoveTargetType.Player;
		EntityId = 0;
		IsLookDir = false;
		NullMask = 0;
	}
}
