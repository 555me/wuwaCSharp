namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeNpcAbpStateT
{
	public int EntityId { get; set; }

	public string AbpState { get; set; }

	public IChangeNpcAbpStateT()
	{
		EntityId = 0;
		AbpState = null;
	}
}
