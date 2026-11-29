namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeEntityStateLoopT
{
	public EChangeEntityState Type { get; set; }

	public int EntityId { get; set; }

	public ELoopStateType Circulation { get; set; }

	public IChangeEntityStateLoopT()
	{
		Type = EChangeEntityState.Directly;
		EntityId = 0;
		Circulation = ELoopStateType.Prev;
	}
}
