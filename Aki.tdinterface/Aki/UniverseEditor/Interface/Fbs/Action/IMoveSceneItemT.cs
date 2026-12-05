namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMoveSceneItemT
{
	public int EntityId { get; set; }

	public bool StopBeforeMove { get; set; }

	public TMoveSceneItemUnion MoveConfig { get; set; }

	public bool BypassClientResponse { get; set; }

	public byte NullMask { get; set; }

	public IMoveSceneItemT()
	{
		EntityId = 0;
		StopBeforeMove = false;
		MoveConfig = null;
		BypassClientResponse = false;
		NullMask = 0;
	}
}
