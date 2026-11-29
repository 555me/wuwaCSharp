namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEnrichmentEntitySearchToolT
{
	public int TargetType { get; set; }

	public float Radius { get; set; }

	public float Height { get; set; }

	public IEnrichmentEntitySearchToolT()
	{
		TargetType = 0;
		Radius = 0f;
		Height = 0f;
	}
}
