using Aki.UniverseEditor.Interface.Fbs.Editor;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityDescriptionT
{
	public string Category { get; set; }

	public ETdDeveloper Owner { get; set; }

	public string Status { get; set; }

	public string Description { get; set; }

	public IEntityDescriptionT()
	{
		Category = null;
		Owner = ETdDeveloper.None;
		Status = null;
		Description = null;
	}
}
