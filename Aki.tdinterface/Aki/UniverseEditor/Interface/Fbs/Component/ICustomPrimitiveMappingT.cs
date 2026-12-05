namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICustomPrimitiveMappingT
{
	public string KeyPrefix { get; set; }

	public int Index { get; set; }

	public ICustomPrimitiveMappingT()
	{
		KeyPrefix = null;
		Index = 0;
	}
}
