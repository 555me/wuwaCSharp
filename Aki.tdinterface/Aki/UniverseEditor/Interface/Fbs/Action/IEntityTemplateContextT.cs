namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEntityTemplateContextT
{
	public EVarContext Type { get; set; }

	public string Id { get; set; }

	public IEntityTemplateContextT()
	{
		Type = EVarContext.None;
		Id = null;
	}
}
