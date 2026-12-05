namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityConfigT
{
	public string ComponentsByEntity { get; set; }

	public IEntityConfigT()
	{
		ComponentsByEntity = null;
	}
}
