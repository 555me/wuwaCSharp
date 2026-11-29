namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpawnConfigTypeT
{
	public ESpawnConfigType Type { get; set; }

	public ISpawnConfigTypeT()
	{
		Type = ESpawnConfigType.TemplateMatrix;
	}
}
