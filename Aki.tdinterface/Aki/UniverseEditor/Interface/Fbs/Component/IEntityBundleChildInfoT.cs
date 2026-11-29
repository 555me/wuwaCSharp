namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityBundleChildInfoT
{
	public bool IsDisable { get; set; }

	public int ChildId { get; set; }

	public int EntityId { get; set; }

	public IEntityBundleChildInfoT()
	{
		IsDisable = false;
		ChildId = 0;
		EntityId = 0;
	}
}
