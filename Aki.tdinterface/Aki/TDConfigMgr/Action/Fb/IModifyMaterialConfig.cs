using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IModifyMaterialConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IModifyMaterialConfig Instance;

	public virtual EModifyActorMaterialType Type => (EModifyActorMaterialType)Instance.Type;

	public static IModifyMaterialConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IModifyMaterialConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IModifyMaterialConfig
		{
			Instance = instance.Value
		};
	}
}
