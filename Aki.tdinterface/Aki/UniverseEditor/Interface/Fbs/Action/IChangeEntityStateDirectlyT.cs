namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeEntityStateDirectlyT
{
	public EChangeEntityState Type { get; set; }

	public int EntityId { get; set; }

	public string State { get; set; }

	public bool DelayChange { get; set; }

	public byte NullMask { get; set; }

	public IChangeEntityStateDirectlyT()
	{
		Type = EChangeEntityState.Directly;
		EntityId = 0;
		State = null;
		DelayChange = false;
		NullMask = 0;
	}
}
