using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFanInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFanInteractType Instance;

	public virtual EFanInteractType Type => (EFanInteractType)Instance.Type;

	public static IFanInteractType Create(Aki.UniverseEditor.Interface.Fbs.Component.IFanInteractType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFanInteractType
		{
			Instance = instance.Value
		};
	}
}
