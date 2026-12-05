namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPointGroupGenerateTypeT
{
	public EPointGroupGenerateType Type { get; set; }

	public IPointGroupGenerateTypeT()
	{
		Type = EPointGroupGenerateType.Layer;
	}
}
