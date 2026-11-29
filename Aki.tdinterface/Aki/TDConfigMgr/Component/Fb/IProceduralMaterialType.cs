using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IProceduralMaterialType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IProceduralMaterialType Instance;

	public virtual EProceduralMaterialType Type => (EProceduralMaterialType)Instance.Type;

	public static IProceduralMaterialType Create(Aki.UniverseEditor.Interface.Fbs.Component.IProceduralMaterialType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IProceduralMaterialType
		{
			Instance = instance.Value
		};
	}
}
