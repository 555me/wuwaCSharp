namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IProceduralMaterialTypeT
{
	public EProceduralMaterialType Type { get; set; }

	public IProceduralMaterialTypeT()
	{
		Type = EProceduralMaterialType.CustomPrimitiveData;
	}
}
